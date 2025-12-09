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
public class RatingsController : ControllerBase
{
    private readonly IRatingRepository _repository;

    public RatingsController(IRatingRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RatingDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(r => new RatingDto
        {
            Id = r.Id,
            Score = r.Score,
            BookId = r.BookId,
            BookName = r.Book?.Name ?? string.Empty,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        }));

    [HttpGet("{id}")]
    public async Task<ActionResult<RatingDto>> GetById(Guid id, CancellationToken ct)
    {
        var rating = await _repository.GetByIdAsync(id, ct);
        return rating == null ? NotFound() : Ok(new RatingDto
        {
            Id = rating.Id,
            Score = rating.Score,
            BookId = rating.BookId,
            BookName = rating.Book?.Name ?? string.Empty,
            CreatedAt = rating.CreatedAt,
            UpdatedAt = rating.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<RatingDto>> Create([FromBody] CreateRatingDto dto, CancellationToken ct)
    {
        var rating = await _repository.AddAsync(Rating.Create(dto.Score, dto.BookId), ct);
        var result = new RatingDto { Id = rating.Id, Score = rating.Score, BookId = rating.BookId, CreatedAt = rating.CreatedAt, UpdatedAt = rating.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
