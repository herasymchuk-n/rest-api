using System;

namespace Domain.Entities;

public class Rating
{
    public Guid Id { get; private set; }
    public int Score { get; private set; }
    public Guid BookId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Book Book { get; private set; } = null!;

    private Rating() { }

    public static Rating Create(int score, Guid bookId)
    {
        if (score < 1 || score > 10)
            throw new ArgumentException("Rating score must be between 1 and 10", nameof(score));

        return new Rating
        {
            Id = Guid.NewGuid(),
            Score = score,
            BookId = bookId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateScore(int score)
    {
        if (score < 1 || score > 10)
            throw new ArgumentException("Rating score must be between 1 and 10", nameof(score));

        Score = score;
        UpdatedAt = DateTime.UtcNow;
    }
}
