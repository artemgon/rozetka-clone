using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed class ExternalLoginValidator : AbstractValidator<ExternalLoginCommand>
{
    private static readonly string[] AllowedProviders = [ "google", "facebook" ];

    public ExternalLoginValidator()
    {
        RuleFor(x => x.Provider)
            .NotEmpty().WithMessage("Provider is required.")
            .Must(p => AllowedProviders.Contains(p.Trim().ToLowerInvariant()))
            .WithMessage($"Supported providers are Google and Facebook.");

        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("External token is required.");
    }
}