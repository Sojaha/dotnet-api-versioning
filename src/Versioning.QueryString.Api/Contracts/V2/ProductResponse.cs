namespace Versioning.QueryString.Api.Contracts.V2;

public sealed record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    string Description,
    string Category);
