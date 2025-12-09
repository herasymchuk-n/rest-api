using Application.DTOs;
using FluentValidation;
using System;

namespace Application.Validators;

public class CreateLibraryValidator : AbstractValidator<CreateLibraryDto>
{
    public CreateLibraryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Library name is required")
            .MaximumLength(255).WithMessage("Library name cannot exceed 255 characters");

        RuleFor(x => x.UserId)
            .NotEqual(Guid.Empty).WithMessage("Valid user ID is required");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");
    }
}

public class UpdateLibraryValidator : AbstractValidator<UpdateLibraryDto>
{
    public UpdateLibraryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Library name is required")
            .MaximumLength(255).WithMessage("Library name cannot exceed 255 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");
    }
}

public class AddBookToLibraryValidator : AbstractValidator<AddBookToLibraryDto>
{
    public AddBookToLibraryValidator()
    {
        RuleFor(x => x.BookId)
            .NotEqual(Guid.Empty).WithMessage("Valid book ID is required");
    }
}
