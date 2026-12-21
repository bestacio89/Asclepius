namespace Asclepius.Application.Roles;

/// <summary>
/// Describes a built-in organizational role available to Asclepius.
/// </summary>
/// <param name="Id">Stable, machine-readable role identifier.</param>
/// <param name="Name">Human-readable role name.</param>
/// <param name="Description">Concise summary of the role's responsibility boundary.</param>
public sealed record RoleDefinition(
    string Id,
    string Name,
    string Description);
