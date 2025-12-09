using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Queries.Books;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookDto?>
{
    private readonly IBookRepository _bookRepository;

    public GetBookByIdQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookDto?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);
        if (book == null) return null;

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
