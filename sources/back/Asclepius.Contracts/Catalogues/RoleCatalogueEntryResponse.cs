namespace Asclepius.Contracts.Catalogues;

/// <summary>
/// Represents one role and the activity templates available for that role.
/// </summary>
/// <param name="Id">Stable role identifier.</param>
/// <param name="Name">Human-readable role name.</param>
/// <param name="Description">Role responsibility description.</param>
/// <param name="Templates">Activity creation defaults associated with the role.</param>
public sealed record RoleCatalogueEntryResponse(
    string Id,
    string Name,
    string Description,
    IReadOnlyList<ActivityTemplateResponse> Templates);
