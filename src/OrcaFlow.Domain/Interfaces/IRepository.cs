using OrcaFlow.Domain.Entities;
using OrcaFlow.Domain.Enums;

namespace OrcaFlow.Domain.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IClientRepository : IRepository<Client>
{
    Task<IEnumerable<Client>> GetActiveClientsAsync(CancellationToken cancellationToken = default);
    Task<Client?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Client>> SearchAsync(string term, CancellationToken cancellationToken = default);
}

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<bool> SkuExistsAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default);
}

public interface IQuoteRepository : IRepository<Quote>
{
    Task<Quote?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Quote?> GetByViewTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<IEnumerable<Quote>> GetBySalesPersonAsync(string salesPersonId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Quote>> GetByClientAsync(Guid clientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Quote>> GetByStatusAsync(QuoteStatus status, CancellationToken cancellationToken = default);
    Task<string> GenerateNextNumberAsync(CancellationToken cancellationToken = default);
    Task<QuoteDashboardStats> GetDashboardStatsAsync(CancellationToken cancellationToken = default);
}

public record QuoteDashboardStats(
    int TotalQuotes,
    int DraftCount,
    int SentCount,
    int WonCount,
    int LostCount,
    decimal TotalWonValue,
    decimal TotalPendingValue,
    double WinRate
);
