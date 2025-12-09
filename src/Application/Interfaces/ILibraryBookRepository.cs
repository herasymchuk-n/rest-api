using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces;

public interface ILibraryBookRepository
{
    Task<IReadOnlyList<LibraryBook>> GetByLibraryAsync(Guid libraryId, CancellationToken cancellationToken = default);
    Task<LibraryBook?> GetByLibraryAndBookAsync(Guid libraryId, Guid bookId, CancellationToken cancellationToken = default);
    Task<LibraryBook> AddAsync(LibraryBook libraryBook, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
