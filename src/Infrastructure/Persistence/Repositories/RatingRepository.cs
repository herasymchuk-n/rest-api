using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

public class RatingRepository : IRatingRepository
{
    private readonly BookCatalogDbContext _context;
    public RatingRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Rating>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Ratings.Include(r => r.Book).ToListAsync(cancellationToken);

    public async Task<Rating?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Ratings.Include(r => r.Book).FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<Rating> AddAsync(Rating rating, CancellationToken cancellationToken = default)
    {
        await _context.Ratings.AddAsync(rating, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return rating;
    }

    public async Task UpdateAsync(Rating rating, CancellationToken cancellationToken = default)
    {
        _context.Ratings.Update(rating);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var rating = await _context.Ratings.FindAsync(new object[] { id }, cancellationToken);
        if (rating != null)
        {
            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
