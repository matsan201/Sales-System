using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Infrastructure.Persistence.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly AppDbContext _context;
    
    public SaleRepository(AppDbContext context) => _context = context;
    
    public Task<Sale?> GetByIdWithDetailsAsync(Guid idSale, CancellationToken ct = default) =>
        _context.Sales
            .Include(s => s.User)
            .Include(s => s.Items)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.IdSale == idSale, ct);

    public Task<Sale?> GetByTicketNumberAsync(string ticketNumber, CancellationToken ct = default) =>
        _context.Sales
            .Include(s => s.User)
            .Include(s => s.Items)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.TicketNumber == ticketNumber, ct);

    public Task<List<Sale>> GetByStatusAsync(SaleStatus status, CancellationToken ct = default) =>
        _context.Sales
            .Include(s => s.Items)
            .Include(s => s.Payments)
            .Where(s => s.Status == status)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);

    public async Task<string> GenerateNextTicketNumberAsync(CancellationToken ct = default)
    {
        var lastTicket = await _context.Sales
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => s.TicketNumber)
            .FirstOrDefaultAsync(ct);

        if (int.TryParse(lastTicket, out var lastNumber))
            return (lastNumber + 1).ToString("D6");

        return "000001";
    }

    public async Task AddAsync(Sale sale, CancellationToken ct = default)
    {
        await _context.Sales.AddAsync(sale, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Sale sale, CancellationToken ct = default)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(ct);
    }
    
    public async Task CompleteSaleInTransactionAsync(
        Sale sale,
        List<Product> productsToUpdate,
        CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            await _context.Sales.AddAsync(sale, ct);
            _context.Products.UpdateRange(productsToUpdate);

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
    
    public async Task VoidInTransactionAsync(
        Sale sale,
        List<Product> productsToUpdate,
        CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            _context.Sales.Update(sale);

            if (productsToUpdate.Count > 0)
                _context.Products.UpdateRange(productsToUpdate);

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}