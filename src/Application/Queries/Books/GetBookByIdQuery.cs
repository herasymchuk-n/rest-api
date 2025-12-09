using Application.DTOs;
using MediatR;
using System;

namespace Application.Queries.Books;

public record GetBookByIdQuery(Guid Id) : IRequest<BookDto?>;
