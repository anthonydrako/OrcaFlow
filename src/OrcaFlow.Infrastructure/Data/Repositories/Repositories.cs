using Microsoft.EntityFrameworkCore;
using OrcaFlow.Domain.Entities;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Domain.Interfaces;

namespace OrcaFlow.Infrastructure.Data.Repositories;

public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(x => x.Id == id, ct);

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        => await _dbSet.ToListAsync(ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
        => await _dbSet.AddAsync(entity, ct);

    public virtual void Update(T entity) => _dbSet.Update(entity);

    public virtual void Remove(T entity) => _dbSet.Remove(entity);
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public UnitOfWork(AppDbContext context) => _context = context;
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}

public class ClientRepository : BaseRepository<Client>, IClientRepository
{
    public ClientRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Client>> GetActiveClientsAsync(CancellationToken ct = default)
        => await _dbSet.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<Client?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(c => c.Email.Value == email.ToLowerInvariant(), ct);

    public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken ct = default)
    {
        var q = _dbSet.Where(c => c.Email.Value == email.ToLowerInvariant());
        if (excludeId.HasValue) q = q.Where(c => c.Id != excludeId.Value);
        return await q.AnyAsync(ct);
    }

    public async Task<IEnumerable<Client>> SearchAsync(string term, CancellationToken ct = default)
    {
        var lower = term.ToLower();
        return await _dbSet
            .Where(c => c.IsActive &&
                (c.Name.ToLower().Contains(lower) ||
                 (c.CompanyName != null && c.CompanyName.ToLower().Contains(lower)) ||
                 c.Email.Value.Contains(lower)))
            .OrderBy(c => c.Name)
            .Take(20)
            .ToListAsync(ct);
    }
}

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync(CancellationToken ct = default)
        => await _dbSet.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(ct);

    public async Task<IEnumerable<Product>> GetByCategoryAsync(string category, CancellationToken ct = default)
        => await _dbSet.Where(p => p.IsActive && p.Category == category).ToListAsync(ct);

    public async Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken ct = default)
        => await _dbSet.Where(p => p.IsActive && p.Category != null)
            .Select(p => p.Category!).Distinct().OrderBy(c => c).ToListAsync(ct);

    public async Task<bool> SkuExistsAsync(string sku, Guid? excludeId = null, CancellationToken ct = default)
    {
        var q = _dbSet.Where(p => p.SKU == sku.ToUpperInvariant());
        if (excludeId.HasValue) q = q.Where(p => p.Id != excludeId.Value);
        return await q.AnyAsync(ct);
    }
}

public class QuoteRepository : BaseRepository<Quote>, IQuoteRepository
{
    public QuoteRepository(AppDbContext ctx) : base(ctx) { }

    public override async Task<IEnumerable<Quote>> GetAllAsync(CancellationToken ct = default)
        => await _dbSet
            .Include(q => q.Client)
            .Include(q => q.Items)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(ct);

    public async Task<Quote?> GetWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await _dbSet
            .Include(q => q.Client)
            .Include(q => q.Items)
            .Include(q => q.Activities)
            .FirstOrDefaultAsync(q => q.Id == id, ct);

    public async Task<Quote?> GetByViewTokenAsync(string token, CancellationToken ct = default)
        => await _dbSet
            .Include(q => q.Client)
            .Include(q => q.Items)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(q => q.ViewToken == token, ct);

    public async Task<IEnumerable<Quote>> GetBySalesPersonAsync(string salesPersonId, CancellationToken ct = default)
        => await _dbSet.Include(q => q.Client)
            .Where(q => q.SalesPersonId == salesPersonId)
            .OrderByDescending(q => q.CreatedAt).ToListAsync(ct);

    public async Task<IEnumerable<Quote>> GetByClientAsync(Guid clientId, CancellationToken ct = default)
        => await _dbSet.Include(q => q.Client)
            .Where(q => q.ClientId == clientId)
            .OrderByDescending(q => q.CreatedAt).ToListAsync(ct);

    public async Task<IEnumerable<Quote>> GetByStatusAsync(QuoteStatus status, CancellationToken ct = default)
        => await _dbSet.Include(q => q.Client).Include(q => q.Items)
            .Where(q => q.Status == status)
            .OrderByDescending(q => q.CreatedAt).ToListAsync(ct);

    public async Task<string> GenerateNextNumberAsync(CancellationToken ct = default)
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Quotes
            .IgnoreQueryFilters()
            .CountAsync(q => q.CreatedAt.Year == year, ct);
        return $"ORC-{year}-{(count + 1):D4}";
    }

    public async Task<QuoteDashboardStats> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var quotes = await _dbSet.Include(q => q.Items).ToListAsync(ct);
        var total = quotes.Count;
        var draft = quotes.Count(q => q.Status == QuoteStatus.Draft);
        var sent = quotes.Count(q => q.Status == QuoteStatus.Sent || q.Status == QuoteStatus.Viewed);
        var won = quotes.Count(q => q.Status == QuoteStatus.Won);
        var lost = quotes.Count(q => q.Status == QuoteStatus.Lost);
        var wonValue = quotes.Where(q => q.Status == QuoteStatus.Won).Sum(q => q.Total);
        var pendingValue = quotes.Where(q => q.Status == QuoteStatus.Sent || q.Status == QuoteStatus.Viewed).Sum(q => q.Total);
        var closed = won + lost;
        var winRate = closed > 0 ? (double)won / closed * 100 : 0;

        return new QuoteDashboardStats(total, draft, sent, won, lost, wonValue, pendingValue, winRate);
    }
}
