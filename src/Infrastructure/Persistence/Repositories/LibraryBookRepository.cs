using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class LibraryBookRepository : ILibraryBookRepository
{
    private readonly BookCatalogDbContext _context;

    public LibraryBookRepository(BookCatalogDbContext context) => _context = context;

    public async Task<IReadOnlyList<LibraryBook>> GetByLibraryAsync(
        Guid libraryId,
        CancellationToken cancellationToken = default) =>
        await _context.LibraryBooks
            .Where(lb => lb.LibraryId == libraryId)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.AuthorBooks)
                    .ThenInclude(ab => ab.Author)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.Publisher)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.Status)
            .ToListAsync(cancellationToken);

    public async Task<LibraryBook?> GetByLibraryAndBookAsync(
        Guid libraryId,
        Guid bookId,
        CancellationToken cancellationToken = default) =>
        await _context.LibraryBooks
            .Where(lb => lb.LibraryId == libraryId && lb.BookId == bookId)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.AuthorBooks)
                    .ThenInclude(ab => ab.Author)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.Publisher)
            .Include(lb => lb.Book)
                .ThenInclude(b => b.Status)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<LibraryBook> AddAsync(LibraryBook libraryBook, CancellationToken cancellationToken = default)
    {
        _context.LibraryBooks.Add(libraryBook);
        await _context.SaveChangesAsync(cancellationToken);
        return libraryBook;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var libraryBook = await _context.LibraryBooks.FindAsync(new object[] { id }, cancellationToken);
        if (libraryBook != null)
        {
            _context.LibraryBooks.Remove(libraryBook);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
