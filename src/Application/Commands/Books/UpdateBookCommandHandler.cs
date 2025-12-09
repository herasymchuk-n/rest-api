using System;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Commands.Books;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, BookDto>
{
    private readonly IBookRepository _bookRepository;

    public UpdateBookCommandHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookDto> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);
        if (book == null)
            throw new Exception($"Book with ID {request.Id} not found");

        book.UpdateDetails(request.Dto.Name, request.Dto.PublisherId, request.Dto.StatusId);
        await _bookRepository.UpdateAsync(book, cancellationToken);

        return new BookDto
        {
            Id = book.Id,
            Name = book.Name,
            PublisherId = book.PublisherId,
            StatusId = book.StatusId,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }
}
