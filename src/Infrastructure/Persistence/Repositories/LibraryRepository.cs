using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly BookCatalogDbContext _context;

    public LibraryRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Library>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Libraries.ToListAsync(cancellationToken);

    public async Task<Library?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Libraries
            .Include(l => l.Books)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Library>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _context.Libraries
            .Where(l => l.UserId == userId)
            .Include(l => l.Books)
            .ToListAsync(cancellationToken);

    public async Task<Library> AddAsync(Library library, CancellationToken cancellationToken = default)
    {
        _context.Libraries.Add(library);
        await _context.SaveChangesAsync(cancellationToken);
        return library;
    }

    public async Task UpdateAsync(Library library, CancellationToken cancellationToken = default)
    {
        _context.Libraries.Update(library);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var library = await GetByIdAsync(id, cancellationToken);
        if (library != null)
        {
            _context.Libraries.Remove(library);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
