using System.Collections.Generic;
using Application.DTOs;
using MediatR;

namespace Application.Queries.Books;

public record GetAllBooksQuery : IRequest<IReadOnlyList<BookDto>>;
