using Asclepius.Application.Roles;

namespace Asclepius.Application.Capabilities;

/// <summary>
/// Provides immutable role-to-capability policy metadata for the built-in roles.
/// It does not resolve authenticated identities, persisted role assignments, or resource authorization.
/// </summary>
public static class BuiltInRoleCapabilityPolicies
{
    private static readonly RoleCapabilityGrant[] Grants =
    [
        // Database Administrator
        new(BuiltInRoles.DatabaseAdministratorId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.DatabaseAdministratorId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // DevOps Engineer
        new(BuiltInRoles.DevOpsEngineerId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.DevOpsEngineerId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // Frontend Developer
        new(BuiltInRoles.FrontendDeveloperId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.FrontendDeveloperId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // Backend Developer
        new(BuiltInRoles.BackendDeveloperId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.BackendDeveloperId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // Fullstack Developer
        new(BuiltInRoles.FullstackDeveloperId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.FullstackDeveloperId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // AI Engineer
        new(BuiltInRoles.AiEngineerId, BuiltInCapabilities.ActivityEngineeringFieldsUpdateId),
        new(BuiltInRoles.AiEngineerId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // QA Engineer: completion reporting only; QA is not implicitly an engineering role.
        new(BuiltInRoles.QaEngineerId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // Software Architect
        new(BuiltInRoles.SoftwareArchitectId, BuiltInCapabilities.ActivityDeliveryFieldsUpdateId),
        new(BuiltInRoles.SoftwareArchitectId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId),

        // Project Manager (combined PM and TPM responsibilities)
        new(BuiltInRoles.ProjectManagerId, BuiltInCapabilities.ActivityDeliveryFieldsUpdateId),
        new(BuiltInRoles.ProjectManagerId, BuiltInCapabilities.ActivityCompletionSummaryUpdateId)
    ];

    private static readonly IReadOnlyList<RoleCapabilityGrant> ReadOnlyGrants =
        Array.AsReadOnly(Grants);

    /// <summary>Gets every built-in role-to-capability grant in canonical policy order.</summary>
    public static IReadOnlyList<RoleCapabilityGrant> All => ReadOnlyGrants;

    /// <summary>
    /// Gets the grants declared for one built-in role.
    /// Unknown non-empty role identifiers return an empty collection.
    /// </summary>
    /// <param name="roleId">Stable role identifier.</param>
    /// <returns>An immutable collection of grants for the requested role.</returns>
    /// <exception cref="ArgumentException">The role identifier is null, empty, or whitespace.</exception>
    public static IReadOnlyList<RoleCapabilityGrant> GetForRole(string roleId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleId);

        var matches = Array.FindAll(
            Grants,
            grant => string.Equals(grant.RoleId, roleId, StringComparison.Ordinal));

        return Array.AsReadOnly(matches);
    }

    /// <summary>
    /// Resolves the deterministic union of capability definitions declared by the supplied roles.
    /// This operation combines metadata only; it does not authorize an actor or resource operation.
    /// Unknown non-empty role identifiers contribute no capabilities.
    /// </summary>
    /// <param name="roleIds">Role identifiers assigned by an external identity boundary.</param>
    /// <returns>Unique capability definitions in canonical capability order.</returns>
    /// <exception cref="ArgumentNullException">The role identifier collection is null.</exception>
    /// <exception cref="ArgumentException">A role identifier is null, empty, or whitespace.</exception>
    public static IReadOnlyList<CapabilityDefinition> ResolveForRoles(IEnumerable<string> roleIds)
    {
        ArgumentNullException.ThrowIfNull(roleIds);

        var assignedRoleIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var roleId in roleIds)
        {
            if (string.IsNullOrWhiteSpace(roleId))
                throw new ArgumentException(
                    "Role identifiers cannot be null, empty, or whitespace.",
                    nameof(roleIds));

            assignedRoleIds.Add(roleId);
        }

        if (assignedRoleIds.Count == 0)
            return Array.Empty<CapabilityDefinition>();

        var grantedCapabilityIds = Grants
            .Where(grant => assignedRoleIds.Contains(grant.RoleId))
            .Select(grant => grant.CapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        var resolved = BuiltInCapabilities.All
            .Where(capability => grantedCapabilityIds.Contains(capability.Id))
            .ToArray();

        return Array.AsReadOnly(resolved);
    }
}
