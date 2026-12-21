#nullable enable

using Asclepius.Contracts.Catalogues;

namespace Asclepius.Application.Roles;

/// <summary>
/// Projects application-owned role and activity catalogue metadata into shared response contracts.
/// </summary>
public static class ActivityCatalogueResponseFactory
{
    /// <summary>
    /// Creates a response containing every built-in role and its resolved built-in and organization templates.
    /// </summary>
    /// <param name="organizationId">Organization requesting the catalogue.</param>
    /// <param name="organizationCatalogue">Optional organization-specific catalogue extension.</param>
    /// <returns>An immutable response projection in canonical role and template order.</returns>
    public static ActivityCatalogueResponse Create(
        Guid organizationId,
        OrganizationActivityCatalogue? organizationCatalogue = null)
    {
        var templates = ActivityCatalogueResolver.Resolve(organizationId, organizationCatalogue);

        var roles = new RoleCatalogueEntryResponse[BuiltInRoles.All.Count];

        for (var roleIndex = 0; roleIndex < BuiltInRoles.All.Count; roleIndex++)
        {
            var role = BuiltInRoles.All[roleIndex];
            var roleTemplates = templates
                .Where(template => string.Equals(template.RoleId, role.Id, StringComparison.Ordinal))
                .Select(template => new ActivityTemplateResponse(
                    template.Id,
                    template.RoleId,
                    template.Title,
                    template.TechSummary,
                    template.PlainSummary))
                .ToArray();

            roles[roleIndex] = new RoleCatalogueEntryResponse(
                role.Id,
                role.Name,
                role.Description,
                Array.AsReadOnly(roleTemplates));
        }

        return new ActivityCatalogueResponse(Array.AsReadOnly(roles));
    }
}
