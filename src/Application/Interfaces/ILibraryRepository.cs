using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces;

public interface ILibraryRepository
{
    Task<IReadOnlyList<Library>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Library?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Library>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Library> AddAsync(Library library, CancellationToken cancellationToken = default);
    Task UpdateAsync(Library library, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
