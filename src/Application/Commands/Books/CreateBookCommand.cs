using Application.DTOs;
using MediatR;

namespace Application.Commands.Books;

public record CreateBookCommand(CreateBookDto Dto) : IRequest<BookDto>;
