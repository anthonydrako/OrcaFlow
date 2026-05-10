namespace OrcaFlow.Application.Common.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateQuotePdfAsync(DTOs.QuoteDto quote, CancellationToken ct = default);
}

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
