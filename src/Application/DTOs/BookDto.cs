using System;
using System.Collections.Generic;

namespace Application.DTOs;

public record BookDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid PublisherId { get; init; }
    public string PublisherName { get; init; } = string.Empty;
    public Guid StatusId { get; init; }
    public string StatusName { get; init; } = string.Empty;
    public List<Guid> AuthorIds { get; init; } = new();
    public List<Guid> GenreIds { get; init; } = new();
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateBookDto
{
    public required string Name { get; init; }
    public required Guid PublisherId { get; init; }
    public required Guid StatusId { get; init; }
    public List<Guid> AuthorIds { get; init; } = new();
    public List<Guid> GenreIds { get; init; } = new();
}

public record UpdateBookDto
{
    public required string Name { get; init; }
    public required Guid PublisherId { get; init; }
    public required Guid StatusId { get; init; }
    public List<Guid> AuthorIds { get; init; } = new();
    public List<Guid> GenreIds { get; init; } = new();
}
