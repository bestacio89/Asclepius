namespace Asclepius.Contracts.Catalogues;

/// <summary>
/// Represents the role-based activity catalogue available to a caller.
/// </summary>
/// <param name="Roles">Role definitions and their available activity templates.</param>
public sealed record ActivityCatalogueResponse(
    IReadOnlyList<RoleCatalogueEntryResponse> Roles);
