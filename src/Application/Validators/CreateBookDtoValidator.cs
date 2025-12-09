using Application.DTOs;
using FluentValidation;
using System;

namespace Application.Validators;

public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Book name is required")
            .MaximumLength(200).WithMessage("Book name cannot exceed 200 characters");

        RuleFor(x => x.PublisherId)
            .NotEqual(Guid.Empty).WithMessage("Valid publisher ID is required");  

        RuleFor(x => x.StatusId)
            .NotEqual(Guid.Empty).WithMessage("Valid status ID is required");     
    }
}
