using System;

namespace Application.DTOs;

public record StatusDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateStatusDto
{
    public required string Name { get; init; }
}

public record UpdateStatusDto
{
    public required string Name { get; init; }
}
