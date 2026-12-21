namespace Asclepius.Contracts.Catalogues;

/// <summary>
/// Represents suggested values for creating one canonical Activity.
/// </summary>
/// <param name="Id">Stable template identifier.</param>
/// <param name="RoleId">Stable identifier of the role this template supports.</param>
/// <param name="Title">Suggested Activity title.</param>
/// <param name="TechSummary">Suggested technical context.</param>
/// <param name="PlainSummary">Suggested plain-language context.</param>
public sealed record ActivityTemplateResponse(
    string Id,
    string RoleId,
    string Title,
    string TechSummary,
    string PlainSummary);
