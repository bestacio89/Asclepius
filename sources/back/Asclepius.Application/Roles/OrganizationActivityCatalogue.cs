namespace Asclepius.Application.Roles;

/// <summary>
/// Immutable organization-scoped activity-template extensions.
/// Built-in catalogue entries cannot be replaced or shadowed by organization entries.
/// </summary>
public sealed class OrganizationActivityCatalogue
{
    private readonly IReadOnlyList<OrganizationActivityTemplateDefinition> _templates;

    /// <summary>
    /// Creates a validated, immutable catalogue extension for one organization.
    /// </summary>
    /// <param name="organizationId">Organization that owns the extension.</param>
    /// <param name="templates">Organization-owned template definitions.</param>
    public OrganizationActivityCatalogue(
        Guid organizationId,
        IEnumerable<OrganizationActivityTemplateDefinition> templates)
    {
        if (organizationId == Guid.Empty)
            throw new ArgumentException("A non-empty organization identifier is required.", nameof(organizationId));

        ArgumentNullException.ThrowIfNull(templates);

        var materializedTemplates = templates.ToArray();
        var templateIds = new HashSet<string>(StringComparer.Ordinal);
        var builtInTemplateIds = BuiltInActivityCatalogues.All
            .Select(template => template.Id)
            .ToHashSet(StringComparer.Ordinal);
        var builtInRoleIds = BuiltInRoles.All
            .Select(role => role.Id)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var template in materializedTemplates)
        {
            ArgumentNullException.ThrowIfNull(template);

            if (template.OrganizationId != organizationId)
                throw new ArgumentException(
                    "Every template must belong to the catalogue organization.",
                    nameof(templates));

            if (string.IsNullOrWhiteSpace(template.Id))
                throw new ArgumentException("Template identifiers cannot be empty.", nameof(templates));

            if (string.IsNullOrWhiteSpace(template.RoleId) || !builtInRoleIds.Contains(template.RoleId))
                throw new ArgumentException(
                    $"Template '{template.Id}' must reference an existing built-in role.",
                    nameof(templates));

            if (string.IsNullOrWhiteSpace(template.Title) ||
                string.IsNullOrWhiteSpace(template.TechSummary) ||
                string.IsNullOrWhiteSpace(template.PlainSummary))
            {
                throw new ArgumentException(
                    $"Template '{template.Id}' must provide all creation defaults.",
                    nameof(templates));
            }

            if (builtInTemplateIds.Contains(template.Id))
                throw new ArgumentException(
                    $"Organization template identifier '{template.Id}' collides with a built-in template.",
                    nameof(templates));

            if (!templateIds.Add(template.Id))
                throw new ArgumentException(
                    $"Organization template identifier '{template.Id}' is duplicated.",
                    nameof(templates));
        }

        OrganizationId = organizationId;
        _templates = Array.AsReadOnly(materializedTemplates);
    }

    /// <summary>Gets the organization identifier that scopes this catalogue.</summary>
    public Guid OrganizationId { get; }

    /// <summary>Gets the immutable organization-specific templates.</summary>
    public IReadOnlyList<OrganizationActivityTemplateDefinition> Templates => _templates;
}
