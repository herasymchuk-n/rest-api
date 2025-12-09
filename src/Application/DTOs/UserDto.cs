using System;

namespace Application.DTOs;

public record UserDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

public record CreateUserDto
{
    public required string Username { get; init; }
    public required string Email { get; init; }
}

public record UpdateUserDto
{
    public required string Username { get; init; }
    public required string Email { get; init; }
}
