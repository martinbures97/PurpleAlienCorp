using Microsoft.EntityFrameworkCore;
using PurpleAlienCorp.Catalog.Domain;
using PurpleAlienCorp.Shared.Application;
using PurpleAlienCorp.Shared.Domain.Entities;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

internal sealed class CatalogDbContext : DbContext
{
    private readonly IClock _clock;

    public CatalogDbContext(
        IClock clock,
        DbContextOptions<CatalogDbContext> options) : base(options)
    {
        _clock = clock;
    }

    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);

        base.OnModelCreating(builder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ProcessEntitiesBeforeSave();

        return base.SaveChangesAsync(cancellationToken);
    }

    private void ProcessEntitiesBeforeSave()
    {
        var now = _clock.Now;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry is { State: EntityState.Modified, Entity: IUpdatedAtEntity updatable })
            {
                updatable.UpdatedAt = now;
            }

            if (entry is { State: EntityState.Deleted, Entity: IDeletedAtEntity deletable })
            {
                deletable.DeletedAt = now;
                entry.State = EntityState.Modified;
            }

            if (entry is { State: EntityState.Added, Entity: ICreatedAtEntity creatable })
            {
                creatable.CreatedAt = now;
            }
        }
    }
}