using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Interfaces;

public interface ISaleRepository
{
    Task<Sale?> GetByIdWithDetailsAsync(Guid idSale, CancellationToken cancellationToken = default);
    Task<Sale?> GetByTicketNumberAsync(string ticketNumber, CancellationToken cancellationToken = default);
    Task<List<Sale>> GetByStatusAsync(SaleStatus status, CancellationToken cancellationToken = default);
    Task<string> GenerateNextTicketNumberAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Sale sale, CancellationToken cancellationToken = default);
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
    Task CompleteSaleInTransactionAsync(Sale sale, List<Product> productsToUpdate, CancellationToken cancellationToken = default);
    Task VoidInTransactionAsync(Sale sale, List<Product> productsToUpdate, CancellationToken cancellationToken = default);
    
}