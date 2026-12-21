using Asclepius.Application.Roles;
using Asclepius.Contracts.Catalogues;
using FluentAssertions;

namespace Asclepius.Testing.Application.Roles;

public sealed class ActivityCatalogueResponseFactoryTests
{
    [Fact]
    public void Create_Should_Project_All_BuiltIn_Roles_In_Canonical_Order()
    {
        var response = ActivityCatalogueResponseFactory.Create(Guid.CreateVersion7());

        response.Roles.Should().HaveCount(BuiltInRoles.All.Count);
        response.Roles.Select(role => role.Id)
            .Should()
            .Equal(BuiltInRoles.All.Select(role => role.Id));

        foreach (var role in response.Roles)
        {
            role.Name.Should().NotBeNullOrWhiteSpace();
            role.Description.Should().NotBeNullOrWhiteSpace();
            role.Templates.Should().NotBeEmpty();
            role.Templates.Should().OnlyContain(template => template.RoleId == role.Id);
        }
    }

    [Fact]
    public void Create_Should_Map_BuiltIn_Template_Values_Without_Changing_Them()
    {
        var response = ActivityCatalogueResponseFactory.Create(Guid.CreateVersion7());

        var expected = BuiltInActivityCatalogues.All
            .Select(template => new ActivityTemplateResponse(
                template.Id,
                template.RoleId,
                template.Title,
                template.TechSummary,
                template.PlainSummary))
            .ToArray();

        response.Roles.SelectMany(role => role.Templates)
            .Should()
            .BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }

    [Fact]
    public void Create_Should_Include_Organization_Extensions_Only_For_The_Requested_Organization()
    {
        var organizationId = Guid.CreateVersion7();
        var extension = new OrganizationActivityTemplateDefinition(
            organizationId,
            "organization.backend.specialized-review",
            BuiltInRoles.BackendDeveloperId,
            "Review specialized integration",
            "Review the organization-specific integration boundary and its failure behavior.",
            "Check that the specialized integration works safely for the organization.");

        var catalogue = new OrganizationActivityCatalogue(organizationId, [extension]);

        var response = ActivityCatalogueResponseFactory.Create(organizationId, catalogue);
        var backendRole = response.Roles.Single(role => role.Id == BuiltInRoles.BackendDeveloperId);

        backendRole.Templates.Should().ContainSingle(template =>
            template.Id == extension.Id &&
            template.Title == extension.Title &&
            template.TechSummary == extension.TechSummary &&
            template.PlainSummary == extension.PlainSummary);

        response.Roles.SelectMany(role => role.Templates)
            .Should()
            .HaveCount(BuiltInActivityCatalogues.All.Count + 1);
    }

    [Fact]
    public void Create_Should_Reject_An_Organization_Catalogue_From_Another_Organization()
    {
        var requestedOrganizationId = Guid.CreateVersion7();
        var otherOrganizationId = Guid.CreateVersion7();
        var catalogue = new OrganizationActivityCatalogue(otherOrganizationId, []);

        var act = () => ActivityCatalogueResponseFactory.Create(requestedOrganizationId, catalogue);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_Should_Reject_An_Empty_Organization_Identifier()
    {
        var act = () => ActivityCatalogueResponseFactory.Create(Guid.Empty);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_Should_Expose_ReadOnly_Role_And_Template_Collections()
    {
        var response = ActivityCatalogueResponseFactory.Create(Guid.CreateVersion7());

        response.Roles.Should().NotBeAssignableTo<List<RoleCatalogueEntryResponse>>();

        foreach (var role in response.Roles)
            role.Templates.Should().NotBeOfType<List<ActivityTemplateResponse>>();
    }
}
