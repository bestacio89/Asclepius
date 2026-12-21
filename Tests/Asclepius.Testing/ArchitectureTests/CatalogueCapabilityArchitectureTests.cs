using Asclepius.Application.Capabilities;
using Asclepius.Application.Roles;
using Asclepius.Contracts.Catalogues;
using FluentAssertions;
using System.Reflection;

namespace Asclepius.Testing.ArchitectureTests;

/// <summary>
/// Enforces ownership and dependency boundaries for role catalogues, capability metadata, and shared contracts.
/// </summary>
[Trait("Category", "Architecture")]
public sealed class CatalogueCapabilityArchitectureTests
{
    [Fact]
    public void Contracts_Assembly_Should_Not_Reference_Application_Or_Domain()
    {
        var contractsAssembly = typeof(ActivityCatalogueResponse).Assembly;
        var referencedAssemblyNames = contractsAssembly
            .GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .ToHashSet(StringComparer.Ordinal);

        referencedAssemblyNames.Should().NotContain("Asclepius.Application");
        referencedAssemblyNames.Should().NotContain("Asclepius.Domain");
    }

    [Fact]
    public void Shared_Catalogue_Response_Types_Should_Be_Owned_By_Contracts_Assembly()
    {
        var contractsAssembly = typeof(ActivityCatalogueResponse).Assembly;

        new[]
        {
            typeof(ActivityCatalogueResponse),
            typeof(RoleCatalogueEntryResponse),
            typeof(ActivityTemplateResponse)
        }.Should().OnlyContain(type => type.Assembly == contractsAssembly);
    }

    [Fact]
    public void Catalogue_And_Capability_Metadata_Should_Be_Owned_By_Application_Assembly()
    {
        var applicationAssembly = typeof(BuiltInRoles).Assembly;

        new[]
        {
            typeof(BuiltInRoles),
            typeof(BuiltInActivityCatalogues),
            typeof(OrganizationActivityCatalogue),
            typeof(ActivityCatalogueResolver),
            typeof(ActivityCatalogueResponseFactory),
            typeof(BuiltInCapabilities),
            typeof(BuiltInRoleCapabilityPolicies),
            typeof(RoleCapabilityGrant)
        }.Should().OnlyContain(type => type.Assembly == applicationAssembly);
    }
}
