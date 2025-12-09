using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

public class PublisherRepository : IPublisherRepository
{
    private readonly BookCatalogDbContext _context;
    public PublisherRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Publisher>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Publishers.ToListAsync(cancellationToken);

    public async Task<Publisher?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Publishers.FindAsync(new object[] { id }, cancellationToken);

    public async Task<Publisher> AddAsync(Publisher publisher, CancellationToken cancellationToken = default)
    {
        await _context.Publishers.AddAsync(publisher, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return publisher;
    }

    public async Task UpdateAsync(Publisher publisher, CancellationToken cancellationToken = default)
    {
        _context.Publishers.Update(publisher);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var publisher = await _context.Publishers.FindAsync(new object[] { id }, cancellationToken);
        if (publisher != null)
        {
            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
