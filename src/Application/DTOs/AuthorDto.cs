using System;

namespace Application.DTOs;

public record AuthorDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateAuthorDto
{
    public required string Name { get; init; }
}

public record UpdateAuthorDto
{
    public required string Name { get; init; }
}
