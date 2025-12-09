using MediatR;
using System;

namespace Application.Commands.Books;

public record DeleteBookCommand(Guid Id) : IRequest<Unit>;
