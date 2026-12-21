namespace Asclepius.Application.Roles;

/// <summary>
/// Defines organization-owned defaults for creating one canonical Activity.
/// The organization identifier scopes the template; values are copied at Activity creation time.
/// </summary>
/// <param name="OrganizationId">Tenant that owns this extension.</param>
/// <param name="Id">Stable identifier unique within the organization's combined catalogue.</param>
/// <param name="RoleId">Stable identifier of an existing built-in role.</param>
/// <param name="Title">Suggested Activity title.</param>
/// <param name="TechSummary">Suggested technical context.</param>
/// <param name="PlainSummary">Suggested plain-language context.</param>
public sealed record OrganizationActivityTemplateDefinition(
    Guid OrganizationId,
    string Id,
    string RoleId,
    string Title,
    string TechSummary,
    string PlainSummary);
