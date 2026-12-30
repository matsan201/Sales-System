using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Constants;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Sales;

public class SaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly PermissionGuard _permissionGuard;

    public SaleService(
        ISaleRepository saleRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUser,
        PermissionGuard permissionGuard)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _currentUser = currentUser;
        _permissionGuard = permissionGuard;
    }

    public async Task<SaleResultDto> CompleteSaleAsync(
        CreateSaleRequest request,
        CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
            throw new InvalidOperationException("An authenticated user is required to complete a sale.");

        if (request.Items == null || request.Items.Count == 0)
            throw new InvalidOperationException("Sale must contain at least one item.");

        if (request.Payments == null || request.Payments.Count == 0)
            throw new InvalidOperationException("At least one payment method is required.");

        if (request.DiscountPercentage < 0 || request.SurchargePercentage < 0)
            throw new InvalidOperationException("Discount and surcharge percentages cannot be negative.");

        if (request.DiscountPercentage > 0 || request.SurchargePercentage > 0)
            _permissionGuard.EnsurePermission(PermissionCodes.ActionApplyDiscount);

        var saleItems = new List<SaleItem>();
        var productsToUpdate = new Dictionary<Guid, Product>();
        decimal subtotal = 0m;

        foreach (var itemReq in request.Items)
        {
            if (itemReq.Quantity <= 0)
                throw new InvalidOperationException("Item quantity must be greater than zero.");

            if (!productsToUpdate.TryGetValue(itemReq.ProductId, out var product))
            {
                product = await _productRepository.GetByIdAsync(itemReq.ProductId, ct)
                    ?? throw new KeyNotFoundException($"Product '{itemReq.ProductId}' was not found.");

                if (!product.Status)
                    throw new InvalidOperationException($"Product '{product.Name}' is inactive and cannot be sold.");

                productsToUpdate[product.IdProduct] = product;
            }

            if (product.Stock < itemReq.Quantity)
                throw new InvalidOperationException($"Insufficient stock for '{product.Name}'. Available: {product.Stock}.");

            var lineSubtotal = decimal.Round(product.SalePrice * itemReq.Quantity, 2);
            subtotal += lineSubtotal;

            product.Stock = decimal.Round(product.Stock - itemReq.Quantity, 3);

            saleItems.Add(new SaleItem
            {
                ProductId = product.IdProduct,
                ProductCode = product.Code,
                ProductName = product.Name,
                Quantity = itemReq.Quantity,
                UnitPrice = product.SalePrice,
                PurchasePrice = product.PurchasePrice,
                Subtotal = lineSubtotal,
                IsVoided = false
            });
        }

        subtotal = decimal.Round(subtotal, 2);
        var discountAmount = decimal.Round(subtotal * (request.DiscountPercentage / 100m), 2);
        var surchargeAmount = decimal.Round(subtotal * (request.SurchargePercentage / 100m), 2);
        var total = decimal.Round(subtotal - discountAmount + surchargeAmount, 2);

        if (total < 0)
            throw new InvalidOperationException("Final total cannot be negative.");

        var salePayments = new List<SalePayment>();
        decimal totalPaidApplied = 0m;
        decimal cashChangeDue = 0m;

        foreach (var payReq in request.Payments)
        {
            if (payReq.Amount <= 0)
                throw new InvalidOperationException("Payment amount must be greater than zero.");

            var amountReceived = payReq.PaymentMethod == PaymentMethod.Cash
                ? payReq.AmountReceived
                : payReq.Amount;

            if (payReq.PaymentMethod == PaymentMethod.Cash)
            {
                if (amountReceived < payReq.Amount)
                    throw new InvalidOperationException("Cash received cannot be less than the cash amount applied.");

                cashChangeDue += decimal.Round(amountReceived - payReq.Amount, 2);
            }

            totalPaidApplied += decimal.Round(payReq.Amount, 2);

            salePayments.Add(new SalePayment
            {
                PaymentMethod = payReq.PaymentMethod,
                Amount = decimal.Round(payReq.Amount, 2),
                AmountReceived = decimal.Round(amountReceived, 2),
                CreatedAt = DateTime.UtcNow
            });
        }

        if (totalPaidApplied < total)
            throw new InvalidOperationException($"Payments total (${totalPaidApplied:N2}) does not cover the sale total (${total:N2}).");

        var ticketNumber = await _saleRepository.GenerateNextTicketNumberAsync(ct);

        var sale = new Sale
        {
            TicketNumber = ticketNumber,
            UserId = _currentUser.UserId.Value,
            CustomerId = request.CustomerId,
            Subtotal = subtotal,
            DiscountPercentage = decimal.Round(request.DiscountPercentage, 2),
            SurchargePercentage = decimal.Round(request.SurchargePercentage, 2),
            DiscountAmount = discountAmount,
            SurchargeAmount = surchargeAmount,
            Total = total,
            ChangeDue = decimal.Round(cashChangeDue, 2),
            Status = SaleStatus.Completed,
            CreatedAt = DateTime.UtcNow,
            Items = saleItems,
            Payments = salePayments
        };

        await _saleRepository.CompleteSaleInTransactionAsync(
            sale,
            productsToUpdate.Values.ToList(),
            ct);

        return new SaleResultDto(
            sale.IdSale,
            sale.TicketNumber,
            sale.Subtotal,
            sale.DiscountPercentage,
            sale.SurchargePercentage,
            sale.DiscountAmount,
            sale.SurchargeAmount,
            sale.Total,
            sale.ChangeDue,
            sale.Status,
            sale.CreatedAt,
            sale.Items.Select(i => new SaleItemResultDto(
                i.ProductId, i.ProductCode, i.ProductName, i.Quantity, i.UnitPrice, i.Subtotal)).ToList(),
            sale.Payments.Select(p => new SalePaymentResultDto(
                p.PaymentMethod, p.Amount, p.AmountReceived)).ToList());
    }
    
    public async Task VoidSaleItemAsync(VoidSaleItemRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.ActionVoidSale);

        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
            throw new InvalidOperationException("An authenticated user is required.");

        if (string.IsNullOrWhiteSpace(request.VoidReason))
            throw new InvalidOperationException("A void reason is required.");

        var sale = await _saleRepository.GetByIdWithDetailsAsync(request.SaleId, ct)
            ?? throw new KeyNotFoundException("Sale not found.");

        if (sale.Status == SaleStatus.Voided)
            throw new InvalidOperationException("Cannot void an item from an already voided sale.");

        var item = sale.Items.FirstOrDefault(i => i.IdSaleItem == request.SaleItemId)
            ?? throw new KeyNotFoundException("Sale item not found.");

        if (item.IsVoided)
            throw new InvalidOperationException("This item is already voided.");

        var productsToUpdate = new List<Product>();

        if (sale.Status == SaleStatus.Completed)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, ct)
                ?? throw new KeyNotFoundException($"Product '{item.ProductId}' was not found.");

            product.Stock = decimal.Round(product.Stock + item.Quantity, 3);
            productsToUpdate.Add(product);
        }

        item.IsVoided = true;
        item.VoidReason = request.VoidReason.Trim();
        item.VoidedAt = DateTime.UtcNow;

        var newSubtotal = sale.Items
            .Where(i => !i.IsVoided)
            .Sum(i => i.Subtotal);

        sale.Subtotal = decimal.Round(newSubtotal, 2);
        sale.DiscountAmount = decimal.Round(sale.Subtotal * (sale.DiscountPercentage / 100m), 2);
        sale.SurchargeAmount = decimal.Round(sale.Subtotal * (sale.SurchargePercentage / 100m), 2);
        sale.Total = decimal.Round(sale.Subtotal - sale.DiscountAmount + sale.SurchargeAmount, 2);

        if (sale.Items.All(i => i.IsVoided)) 
        {
            sale.Status = SaleStatus.Voided;
            sale.VoidReason = request.VoidReason.Trim();
            sale.VoidedAt = DateTime.UtcNow;
            sale.VoidedByUserId = _currentUser.UserId.Value;
        }

        await _saleRepository.VoidInTransactionAsync(sale, productsToUpdate, ct);
    }

    public async Task VoidSaleAsync(VoidSaleRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.ActionVoidSale);

        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
            throw new InvalidOperationException("An authenticated user is required.");

        if (string.IsNullOrWhiteSpace(request.VoidReason))
            throw new InvalidOperationException("A void reason is required.");

        var sale = await _saleRepository.GetByIdWithDetailsAsync(request.SaleId, ct)
            ?? throw new KeyNotFoundException("Sale not found.");

        if (sale.Status == SaleStatus.Voided)
            throw new InvalidOperationException("Sale is already voided.");

        var productsToUpdate = new Dictionary<Guid, Product>();
        var reason = request.VoidReason.Trim();
        var now = DateTime.UtcNow;

        if (sale.Status == SaleStatus.Completed)
        {
            foreach (var item in sale.Items.Where(i => !i.IsVoided))
            {
                if (!productsToUpdate.TryGetValue(item.ProductId, out var product))
                {
                    product = await _productRepository.GetByIdAsync(item.ProductId, ct)
                        ?? throw new KeyNotFoundException($"Product '{item.ProductId}' was not found.");

                    productsToUpdate[product.IdProduct] = product;
                }

                product.Stock = decimal.Round(product.Stock + item.Quantity, 3);
            }
        }

        foreach (var item in sale.Items.Where(i => !i.IsVoided))
        {
            item.IsVoided = true;
            item.VoidReason = reason;
            item.VoidedAt = now;
        }

        sale.Status = SaleStatus.Voided;
        sale.VoidReason = reason;
        sale.VoidedAt = now;
        sale.VoidedByUserId = _currentUser.UserId.Value;

        await _saleRepository.VoidInTransactionAsync(sale, productsToUpdate.Values.ToList(), ct);
    }
}