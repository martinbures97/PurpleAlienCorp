namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

internal interface IProductSeeder
{
    Task Seed(int count = 100, CancellationToken cancellationToken = default);
}