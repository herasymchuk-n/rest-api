using System;

namespace Application.DTOs;

public record RatingDto
{
    public Guid Id { get; init; }
    public int Score { get; init; }
    public Guid BookId { get; init; }
    public string BookName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateRatingDto
{
    public required int Score { get; init; }
    public required Guid BookId { get; init; }
}

public record UpdateRatingDto
{
    public required int Score { get; init; }
}
