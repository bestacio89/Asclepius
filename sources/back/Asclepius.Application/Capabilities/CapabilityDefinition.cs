namespace Asclepius.Application.Capabilities;

/// <summary>
/// Describes an application capability that may be granted by built-in role policy metadata.
/// A capability definition is not an authorization decision.
/// </summary>
/// <param name="Id">Stable, machine-readable capability identifier.</param>
/// <param name="Name">Human-readable capability name.</param>
/// <param name="Description">Description of the capability's intended application scope.</param>
public sealed record CapabilityDefinition(
    string Id,
    string Name,
    string Description);
