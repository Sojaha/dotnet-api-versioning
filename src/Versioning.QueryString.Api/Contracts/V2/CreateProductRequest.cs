namespace Versioning.QueryString.Api.Contracts.V2;

public sealed record CreateProductRequest(string Name, decimal Price, string Description, string Category);
