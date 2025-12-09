using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly BookCatalogDbContext _context;
    public AuthorRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Authors.ToListAsync(cancellationToken);

    public async Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Authors.FindAsync(new object[] { id }, cancellationToken);

    public async Task<Author> AddAsync(Author author, CancellationToken cancellationToken = default)
    {
        await _context.Authors.AddAsync(author, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return author;
    }

    public async Task UpdateAsync(Author author, CancellationToken cancellationToken = default)
    {
        _context.Authors.Update(author);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await _context.Authors.FindAsync(new object[] { id }, cancellationToken);
        if (author != null)
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
