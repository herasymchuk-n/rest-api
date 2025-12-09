using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface IRatingRepository
{
    Task<IReadOnlyList<Rating>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Rating?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Rating> AddAsync(Rating rating, CancellationToken cancellationToken = default);
    Task UpdateAsync(Rating rating, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
