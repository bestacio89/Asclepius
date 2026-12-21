#nullable enable

namespace Asclepius.Application.Roles;

/// <summary>
/// Resolves the built-in activity catalogue with optional organization-specific extensions.
/// </summary>
public static class ActivityCatalogueResolver
{
    /// <summary>
    /// Combines the built-in templates with the supplied organization's extensions.
    /// The built-in definitions remain present and are never overridden.
    /// </summary>
    /// <param name="organizationId">Organization requesting its activity catalogue.</param>
    /// <param name="organizationCatalogue">Optional immutable organization extension.</param>
    /// <returns>A read-only combined catalogue in built-in-then-extension order.</returns>
    public static IReadOnlyList<ActivityTemplateDefinition> Resolve(
        Guid organizationId,
        OrganizationActivityCatalogue? organizationCatalogue = null)
    {
        if (organizationId == Guid.Empty)
            throw new ArgumentException("A non-empty organization identifier is required.", nameof(organizationId));

        if (organizationCatalogue is null)
            return BuiltInActivityCatalogues.All;

        if (organizationCatalogue.OrganizationId != organizationId)
            throw new ArgumentException(
                "The supplied catalogue belongs to a different organization.",
                nameof(organizationCatalogue));

        var combined = new ActivityTemplateDefinition[
            BuiltInActivityCatalogues.All.Count + organizationCatalogue.Templates.Count];

        for (var index = 0; index < BuiltInActivityCatalogues.All.Count; index++)
            combined[index] = BuiltInActivityCatalogues.All[index];

        for (var index = 0; index < organizationCatalogue.Templates.Count; index++)
        {
            var extension = organizationCatalogue.Templates[index];

            combined[BuiltInActivityCatalogues.All.Count + index] = new ActivityTemplateDefinition(
                extension.Id,
                extension.RoleId,
                extension.Title,
                extension.TechSummary,
                extension.PlainSummary);
        }

        return Array.AsReadOnly(combined);
    }
}
