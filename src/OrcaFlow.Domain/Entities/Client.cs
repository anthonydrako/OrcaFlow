using OrcaFlow.Domain.ValueObjects;

namespace OrcaFlow.Domain.Entities;

public class Client : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string? CompanyName { get; private set; }
    public Email Email { get; private set; } = default!;
    public PhoneNumber? Phone { get; private set; }
    public Document? Document { get; private set; }
    public Address? Address { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<Quote> _quotes = new();
    public IReadOnlyCollection<Quote> Quotes => _quotes.AsReadOnly();

    private Client() { }

    public static Client Create(
        string name,
        string email,
        string? companyName = null,
        string? phone = null,
        string? document = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Domain.Exceptions.DomainException("Client name is required.");

        return new Client
        {
            Name = name.Trim(),
            Email = new Email(email),
            CompanyName = companyName?.Trim(),
            Phone = phone is not null ? new PhoneNumber(phone) : null,
            Document = document is not null ? new Document(document) : null,
            Notes = notes
        };
    }

    public void Update(string name, string email, string? companyName, string? phone, string? document, string? notes)
    {
        Name = name.Trim();
        Email = new Email(email);
        CompanyName = companyName?.Trim();
        Phone = phone is not null ? new PhoneNumber(phone) : null;
        Document = document is not null ? new Document(document) : null;
        Notes = notes;
        SetUpdated();
    }

    public void Deactivate() { IsActive = false; SetUpdated(); }
    public void Activate() { IsActive = true; SetUpdated(); }
}
