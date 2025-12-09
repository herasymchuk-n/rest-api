using System;
using System.Collections.Generic;

namespace Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid PublisherId { get; private set; }
    public Guid StatusId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Publisher Publisher { get; private set; } = null!;
    public Status Status { get; private set; } = null!;
    public ICollection<AuthorBook> AuthorBooks { get; private set; } = new List<AuthorBook>();
    public ICollection<BookGenre> BookGenres { get; private set; } = new List<BookGenre>();
    public ICollection<Rating> Ratings { get; private set; } = new List<Rating>();

    private Book() { }

    public static Book Create(string name, Guid publisherId, Guid statusId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Book name cannot be empty", nameof(name));

        return new Book
        {
            Id = Guid.NewGuid(),
            Name = name,
            PublisherId = publisherId,
            StatusId = statusId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, Guid publisherId, Guid statusId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Book name cannot be empty", nameof(name));

        Name = name;
        PublisherId = publisherId;
        StatusId = statusId;
        UpdatedAt = DateTime.UtcNow;
    }
}
