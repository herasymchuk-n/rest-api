using System;

namespace Application.DTOs;

public record PublisherDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreatePublisherDto
{
    public required string Name { get; init; }
}

public record UpdatePublisherDto
{
    public required string Name { get; init; }
}
