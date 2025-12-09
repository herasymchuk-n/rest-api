using Application.DTOs;
using MediatR;
using System;

namespace Application.Commands.Books;

public record UpdateBookCommand(Guid Id, UpdateBookDto Dto) : IRequest<BookDto>;
