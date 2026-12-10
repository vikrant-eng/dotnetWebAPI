using FluentValidation;
using MyApplication.Application.DTOs;

namespace MyApplication.Application.Validators;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name is required.").MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
    }
}
