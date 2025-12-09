using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface IPublisherRepository
{
    Task<IReadOnlyList<Publisher>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Publisher?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Publisher> AddAsync(Publisher publisher, CancellationToken cancellationToken = default);
    Task UpdateAsync(Publisher publisher, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
