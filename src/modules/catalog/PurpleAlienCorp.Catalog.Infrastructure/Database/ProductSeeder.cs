using Bogus;
using Microsoft.EntityFrameworkCore;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

internal sealed class ProductSeeder : IProductSeeder
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogQueryService _catalogQueryService;
    private readonly ICatalogUnitOfWork _catalogUnitOfWork;

    public ProductSeeder(
        IProductRepository productRepository,
        ICatalogQueryService catalogQueryService,
        ICatalogUnitOfWork catalogUnitOfWork)
    {
        _productRepository = productRepository;
        _catalogQueryService = catalogQueryService;
        _catalogUnitOfWork = catalogUnitOfWork;
    }

    public async Task Seed(int count = 100, CancellationToken cancellationToken = default)
    {
        if (await _catalogQueryService.Products.AnyAsync(cancellationToken))
            return;

        var faker = new Faker<ProductEntity>()
            .RuleFor(x => x.Id, f => Guid.NewGuid())
            .RuleFor(x => x.Name, f => f.Commerce.ProductName())
            .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
            .RuleFor(x => x.Price, f => decimal.Parse(f.Commerce.Price(5, 500)))
            .RuleFor(x => x.ImgUri, f => f.Image.PicsumUrl(500, 500))
            .RuleFor(x => x.CreatedAt, f => DateTimeOffset.UtcNow);

        var products = faker.Generate(count);

        foreach (var product in products)
        {
            _productRepository.AddProduct(product);
        }
        
        await _catalogUnitOfWork.SaveChangesAsync(cancellationToken);
    }
}