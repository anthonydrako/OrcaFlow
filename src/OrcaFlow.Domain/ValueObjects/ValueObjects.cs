using System.Text.RegularExpressions;
using OrcaFlow.Domain.Exceptions;

namespace OrcaFlow.Domain.ValueObjects;

public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email is required.");

        value = value.Trim().ToLowerInvariant();

        if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new DomainException($"'{value}' is not a valid email address.");

        Value = value;
    }

    public override string ToString() => Value;
    public static implicit operator string(Email e) => e.Value;
}

public record PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Phone number is required.");

        var digits = Regex.Replace(value, @"[^\d+]", "");
        if (digits.Length < 8)
            throw new DomainException("Phone number is too short.");

        Value = value.Trim();
    }

    public override string ToString() => Value;
    public static implicit operator string(PhoneNumber p) => p.Value;
}

public record Document
{
    public string Value { get; }

    public Document(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Document is required.");

        Value = value.Trim();
    }

    public override string ToString() => Value;
    public static implicit operator string(Document d) => d.Value;
}

public record Address
{
    public string Street { get; }
    public string? Number { get; }
    public string? Complement { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public string Country { get; }

    public Address(string street, string city, string state, string zipCode,
        string country = "BR", string? number = null, string? complement = null)
    {
        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
        Country = country;
        Number = number;
        Complement = complement;
    }

    public override string ToString() =>
        $"{Street}, {Number} {Complement} - {City}/{State} - {ZipCode}".Replace("  ", " ").Trim();
}
