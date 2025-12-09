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
public class GenresController : ControllerBase
{
    private readonly IGenreRepository _repository;

    public GenresController(IGenreRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(g => new GenreDto
        {
            Id = g.Id,
            Name = g.Name,
            CreatedAt = g.CreatedAt,
            UpdatedAt = g.UpdatedAt
        }));

    [HttpGet("{id}")]
    public async Task<ActionResult<GenreDto>> GetById(Guid id, CancellationToken ct)
    {
        var genre = await _repository.GetByIdAsync(id, ct);
        return genre == null ? NotFound() : Ok(new GenreDto
        {
            Id = genre.Id,
            Name = genre.Name,
            CreatedAt = genre.CreatedAt,
            UpdatedAt = genre.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> Create([FromBody] CreateGenreDto dto, CancellationToken ct)
    {
        var genre = await _repository.AddAsync(Genre.Create(dto.Name), ct);
        var result = new GenreDto { Id = genre.Id, Name = genre.Name, CreatedAt = genre.CreatedAt, UpdatedAt = genre.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GenreDto>> Update(Guid id, [FromBody] UpdateGenreDto dto, CancellationToken ct)
    {
        var genre = await _repository.GetByIdAsync(id, ct);
        if (genre == null) return NotFound();
        genre.UpdateName(dto.Name);
        await _repository.UpdateAsync(genre, ct);
        return Ok(new GenreDto { Id = genre.Id, Name = genre.Name, CreatedAt = genre.CreatedAt, UpdatedAt = genre.UpdatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
