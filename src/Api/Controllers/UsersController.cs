using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

using DomainUser = Domain.Entities.User;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repository;

    public UsersController(IUserRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        }).ToList());

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken ct)
    {
        var user = await _repository.GetByIdAsync(id, ct);
        return user == null ? NotFound() : Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto dto, CancellationToken ct)
    {
        var user = await _repository.AddAsync(DomainUser.Create(dto.Username, dto.Email), ct);
        var result = new UserDto { Id = user.Id, Username = user.Username, Email = user.Email, CreatedAt = user.CreatedAt, UpdatedAt = user.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        var user = await _repository.GetByIdAsync(id, ct);
        if (user == null) return NotFound();
        user.UpdateProfile(dto.Username, dto.Email);
        await _repository.UpdateAsync(user, ct);
        return Ok(new UserDto { Id = user.Id, Username = user.Username, Email = user.Email, CreatedAt = user.CreatedAt, UpdatedAt = user.UpdatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
