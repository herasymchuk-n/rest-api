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
public class StatusesController : ControllerBase
{
    private readonly IStatusRepository _repository;

    public StatusesController(IStatusRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StatusDto>>> GetAll(CancellationToken ct) =>
        Ok((await _repository.GetAllAsync(ct)).Select(s => new StatusDto
        {
            Id = s.Id,
            Name = s.Name,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        }));

    [HttpGet("{id}")]
    public async Task<ActionResult<StatusDto>> GetById(Guid id, CancellationToken ct)
    {
        var status = await _repository.GetByIdAsync(id, ct);
        return status == null ? NotFound() : Ok(new StatusDto
        {
            Id = status.Id,
            Name = status.Name,
            CreatedAt = status.CreatedAt,
            UpdatedAt = status.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<StatusDto>> Create([FromBody] CreateStatusDto dto, CancellationToken ct)
    {
        var status = await _repository.AddAsync(Status.Create(dto.Name), ct);
        var result = new StatusDto { Id = status.Id, Name = status.Name, CreatedAt = status.CreatedAt, UpdatedAt = status.UpdatedAt };
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<StatusDto>> Update(Guid id, [FromBody] UpdateStatusDto dto, CancellationToken ct)
    {
        var status = await _repository.GetByIdAsync(id, ct);
        if (status == null) return NotFound();
        status.UpdateName(dto.Name);
        await _repository.UpdateAsync(status, ct);
        return Ok(new StatusDto { Id = status.Id, Name = status.Name, CreatedAt = status.CreatedAt, UpdatedAt = status.UpdatedAt });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repository.DeleteAsync(id, ct);
        return NoContent();
    }
}
