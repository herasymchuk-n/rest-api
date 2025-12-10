using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrariesController : ControllerBase
{
    private readonly ILibraryRepository _libraryRepository;
    private readonly ILibraryBookRepository _libraryBookRepository;
    private readonly IBookRepository _bookRepository;

    public LibrariesController(
        ILibraryRepository libraryRepository,
        ILibraryBookRepository libraryBookRepository,
        IBookRepository bookRepository)
    {
        _libraryRepository = libraryRepository;
        _libraryBookRepository = libraryBookRepository;
        _bookRepository = bookRepository;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IReadOnlyList<LibraryDto>>> GetByUser(Guid userId, CancellationToken ct) =>
        Ok((await _libraryRepository.GetByUserAsync(userId, ct)).Select(l => new LibraryDto
        {
            Id = l.Id,
            Name = l.Name,
            Description = l.Description,
            UserId = l.UserId,
            CreatedAt = l.CreatedAt,
            UpdatedAt = l.UpdatedAt
        }).ToList());

    [HttpPost]
    public async Task<ActionResult<LibraryDto>> Create([FromBody] CreateLibraryDto dto, CancellationToken ct)
    {
        var library = await _libraryRepository.AddAsync(Library.Create(dto.Name, dto.UserId, dto.Description), ct);
        var result = new LibraryDto
        {
            Id = library.Id,
            Name = library.Name,
            Description = library.Description,
            UserId = library.UserId,
            CreatedAt = library.CreatedAt,
            UpdatedAt = library.UpdatedAt
        };
        return CreatedAtAction(nameof(GetByUser), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LibraryDto>> Update(Guid id, [FromBody] UpdateLibraryDto dto, CancellationToken ct)
    {
        var library = await _libraryRepository.GetByIdAsync(id, ct);
        if (library == null) return NotFound();
        library.Update(dto.Name, dto.Description);
        await _libraryRepository.UpdateAsync(library, ct);
        return Ok(new LibraryDto
        {
            Id = library.Id,
            Name = library.Name,
            Description = library.Description,
            UserId = library.UserId,
            CreatedAt = library.CreatedAt,
            UpdatedAt = library.UpdatedAt
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _libraryRepository.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{libraryId}/books")]
    public async Task<ActionResult<IReadOnlyList<LibraryBookDetailDto>>> GetBooks(Guid libraryId, CancellationToken ct)
    {
        var libraryBooks = await _libraryBookRepository.GetByLibraryAsync(libraryId, ct);

        var result = libraryBooks.Select(lb => new LibraryBookDetailDto
        {
            LibraryBookId = lb.Id,
            BookId = lb.BookId,
            BookName = lb.Book.Name,
            Authors = string.Join(", ", lb.Book.AuthorBooks.Select(ab => ab.Author.Name)),
            Genres = string.Join(", ", lb.Book.BookGenres.Select(bg => bg.Genre.Name)),
            Publisher = lb.Book.Publisher.Name,
            Status = lb.Book.Status.Name,
            AddedAt = lb.AddedAt
        }).ToList();

        return Ok(result);
    }

    [HttpPost("{libraryId}/books")]
    public async Task<ActionResult> AddBook(Guid libraryId, [FromBody] AddBookToLibraryDto dto, CancellationToken ct)
    {
        var library = await _libraryRepository.GetByIdAsync(libraryId, ct);
        if (library == null) return NotFound($"Library with ID {libraryId} not found");

        var book = await _bookRepository.GetByIdAsync(dto.BookId, ct);
        if (book == null) return NotFound($"Book with ID {dto.BookId} not found");

        var libraryBook = LibraryBook.Create(libraryId, dto.BookId); 
        await _libraryBookRepository.AddAsync(libraryBook, ct);

        return CreatedAtAction(
            nameof(GetBooks),
            new { libraryId = libraryId },
            new
            {
                libraryBookId = libraryBook.Id,
                libraryId = libraryId,
                bookId = dto.BookId
            });
    }


    [HttpDelete("books/{libraryBookId}")]
    public async Task<ActionResult> RemoveBook(Guid libraryBookId, CancellationToken ct)
    {
        await _libraryBookRepository.DeleteAsync(libraryBookId, ct);
        return NoContent();
    }
}
