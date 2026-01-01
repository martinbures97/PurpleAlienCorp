using PurpleAlienCorp.Shared.Domain;

namespace PurpleAlienCorp.Catalog.Domain;

public sealed class ProductDescriptionCannotBeEmptyException()
    : DomainException("Product description cannot be null or empty.");