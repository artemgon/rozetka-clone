using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        
        var normalized = email.Trim().ToLowerInvariant();
        if (!normalized.Contains('@') || !normalized.Contains('.'))
            throw new ArgumentException("Invalid email format.", nameof(email));
        return new Email(normalized);   
    }
    public override string ToString() => Value;
}
