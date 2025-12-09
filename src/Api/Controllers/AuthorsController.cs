using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorRepository _repository;

    public AuthorsController(IAuthorRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(a => new AuthorDto
        {
            Id = a.Id,
            Name = a.Name,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt
        }));

    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDto>> GetById(Guid id, CancellationToken ct)
    {
        var author = await _repository.GetByIdAsync(id, ct);
        return author == null ? NotFound() : Ok(new AuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            CreatedAt = author.CreatedAt,
            UpdatedAt = author.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateAuthorDto dto, CancellationToken ct)
    {
        var author = await _repository.AddAsync(Author.Create(dto.Name), ct);
        var result = new AuthorDto { Id = author.Id, Name = author.Name, CreatedAt = author.CreatedAt, UpdatedAt = author.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult<AuthorDto>> Update(Guid id, [FromBody] UpdateAuthorDto dto, CancellationToken ct)
    {
        var author = await _repository.GetByIdAsync(id, ct);
        if (author == null) return NotFound();
        author.UpdateName(dto.Name);
        await _repository.UpdateAsync(author, ct);
        return Ok(new AuthorDto { Id = author.Id, Name = author.Name, CreatedAt = author.CreatedAt, UpdatedAt = author.UpdatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
