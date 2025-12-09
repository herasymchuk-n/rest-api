using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface IStatusRepository
{
    Task<IReadOnlyList<Status>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Status?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Status> AddAsync(Status status, CancellationToken cancellationToken = default);
    Task UpdateAsync(Status status, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
