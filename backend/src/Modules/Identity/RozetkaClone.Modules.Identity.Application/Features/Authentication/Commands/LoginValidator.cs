using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}
