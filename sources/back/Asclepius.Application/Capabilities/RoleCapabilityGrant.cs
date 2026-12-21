namespace Asclepius.Application.Capabilities;

/// <summary>
/// Declares that a built-in role is eligible for one application capability.
/// This metadata is not proof of a user's role assignment or resource authorization.
/// </summary>
/// <param name="RoleId">Stable built-in role identifier.</param>
/// <param name="CapabilityId">Stable capability identifier.</param>
public sealed record RoleCapabilityGrant(
    string RoleId,
    string CapabilityId);
