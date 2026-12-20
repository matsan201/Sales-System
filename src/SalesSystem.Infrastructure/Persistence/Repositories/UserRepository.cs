using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Users.Include(u => u.Role).OrderBy(u => u.FullName).ToListAsync(cancellationToken);

    public Task<List<Role>> GetAllRolesAsync(CancellationToken cancellationToken = default) =>
        _context.Roles.OrderBy(r => r.Name).ToListAsync(cancellationToken);

    public Task<bool> UsernameExistsAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default) =>
        _context.Users.AnyAsync(
            u => u.Username == username && (!excludeUserId.HasValue || u.Id != excludeUserId.Value),
            cancellationToken);

    public Task<bool> HasOperationalHistoryAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(false);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}