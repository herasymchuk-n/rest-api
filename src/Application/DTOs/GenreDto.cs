using System;

namespace Application.DTOs;

public record GenreDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateGenreDto
{
    public required string Name { get; init; }
}

public record UpdateGenreDto
{
    public required string Name { get; init; }
}
