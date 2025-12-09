using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

public class StatusRepository : IStatusRepository
{
    private readonly BookCatalogDbContext _context;
    public StatusRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Status>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Statuses.ToListAsync(cancellationToken);

    public async Task<Status?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Statuses.FindAsync(new object[] { id }, cancellationToken);

    public async Task<Status> AddAsync(Status status, CancellationToken cancellationToken = default)
    {
        await _context.Statuses.AddAsync(status, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return status;
    }

    public async Task UpdateAsync(Status status, CancellationToken cancellationToken = default)
    {
        _context.Statuses.Update(status);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var status = await _context.Statuses.FindAsync(new object[] { id }, cancellationToken);
        if (status != null)
        {
            _context.Statuses.Remove(status);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
