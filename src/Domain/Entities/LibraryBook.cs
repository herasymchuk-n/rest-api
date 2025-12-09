using System;

namespace Domain.Entities;

public class LibraryBook
{
    public Guid Id { get; private set; }
    public Guid LibraryId { get; private set; } 
    public Guid BookId { get; private set; }
    public DateTime AddedAt { get; private set; }

    public Library Library { get; private set; } = null!;
    public Book Book { get; private set; } = null!;

    private LibraryBook() { }

    public static LibraryBook Create(Guid libraryId, Guid bookId)
    {
        if (libraryId == Guid.Empty)
            throw new ArgumentException("Library ID cannot be empty", nameof(libraryId));
        if (bookId == Guid.Empty)
            throw new ArgumentException("Book ID cannot be empty", nameof(bookId));

        return new LibraryBook
        {
            Id = Guid.NewGuid(),
            LibraryId = libraryId,
            BookId = bookId,
            AddedAt = DateTime.UtcNow
        };
    }
}
