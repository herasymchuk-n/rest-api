using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly BookCatalogDbContext _context;
    public GenreRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Genres.ToListAsync(cancellationToken);

    public async Task<Genre?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Genres.FindAsync(new object[] { id }, cancellationToken);

    public async Task<Genre> AddAsync(Genre genre, CancellationToken cancellationToken = default)
    {
        await _context.Genres.AddAsync(genre, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return genre;
    }

    public async Task UpdateAsync(Genre genre, CancellationToken cancellationToken = default)
    {
        _context.Genres.Update(genre);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var genre = await _context.Genres.FindAsync(new object[] { id }, cancellationToken);
        if (genre != null)
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
