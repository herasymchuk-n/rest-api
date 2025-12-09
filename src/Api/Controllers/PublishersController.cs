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
public class PublishersController : ControllerBase
{
    private readonly IPublisherRepository _repository;

    public PublishersController(IPublisherRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PublisherDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(p => new PublisherDto
        {
            Id = p.Id,
            Name = p.Name,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        }));

    [HttpGet("{id}")]
    public async Task<ActionResult<PublisherDto>> GetById(Guid id, CancellationToken ct)
    {
        var publisher = await _repository.GetByIdAsync(id, ct);
        return publisher == null ? NotFound() : Ok(new PublisherDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            CreatedAt = publisher.CreatedAt,
            UpdatedAt = publisher.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<PublisherDto>> Create([FromBody] CreatePublisherDto dto, CancellationToken ct)
    {
        var publisher = await _repository.AddAsync(Publisher.Create(dto.Name), ct);
        var result = new PublisherDto { Id = publisher.Id, Name = publisher.Name, CreatedAt = publisher.CreatedAt, UpdatedAt = publisher.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PublisherDto>> Update(Guid id, [FromBody] UpdatePublisherDto dto, CancellationToken ct)
    {
        var publisher = await _repository.GetByIdAsync(id, ct);
        if (publisher == null) return NotFound();
        publisher.UpdateName(dto.Name);
        await _repository.UpdateAsync(publisher, ct);
        return Ok(new PublisherDto { Id = publisher.Id, Name = publisher.Name, CreatedAt = publisher.CreatedAt, UpdatedAt = publisher.UpdatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
