using System;
using System.Collections.Generic;

namespace Application.DTOs;

public record LibraryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Guid UserId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateLibraryDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required Guid UserId { get; init; }
}

public record UpdateLibraryDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}

public record LibraryBookDetailDto
{
    public Guid LibraryBookId { get; init; }
    public Guid BookId { get; init; }
    public string BookName { get; init; } = string.Empty;
    public string Authors { get; init; } = string.Empty; 
    public string Genres { get; init; } = string.Empty; 
    public string Publisher { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime AddedAt { get; init; }
}

public record AddBookToLibraryDto
{
    public required Guid BookId { get; init; }
}
