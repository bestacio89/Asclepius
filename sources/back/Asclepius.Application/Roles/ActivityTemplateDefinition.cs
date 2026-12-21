namespace Asclepius.Application.Roles;

/// <summary>
/// Provides suggested defaults for creating one canonical Activity.
/// Template values are copied at creation time and are not linked to the resulting Activity.
/// </summary>
/// <param name="Id">Stable, machine-readable template identifier.</param>
/// <param name="RoleId">Stable identifier of the built-in role this template supports.</param>
/// <param name="Title">Suggested Activity title.</param>
/// <param name="TechSummary">Suggested technical context for the Activity.</param>
/// <param name="PlainSummary">Suggested plain-language context for the Activity.</param>
public sealed record ActivityTemplateDefinition(
    string Id,
    string RoleId,
    string Title,
    string TechSummary,
    string PlainSummary);
