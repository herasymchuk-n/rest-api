using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Commands.Books;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookDto>
{
    private readonly IBookRepository _bookRepository;

    public CreateBookCommandHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var book = Book.Create(request.Dto.Name, request.Dto.PublisherId, request.Dto.StatusId);
        var createdBook = await _bookRepository.AddAsync(book, cancellationToken);

        return new BookDto
        {
            Id = createdBook.Id,
            Name = createdBook.Name,
            PublisherId = createdBook.PublisherId,
            StatusId = createdBook.StatusId,
            CreatedAt = createdBook.CreatedAt,
            UpdatedAt = createdBook.UpdatedAt
        };
    }
}
