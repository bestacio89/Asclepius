using Asclepius.Application.Roles;
using FluentAssertions;

namespace Asclepius.Testing.Application.Roles;

public sealed class OrganizationActivityCatalogueTests
{
    [Fact]
    public void Resolve_Without_Organization_Extensions_Should_Return_BuiltIn_Catalogue()
    {
        var resolved = ActivityCatalogueResolver.Resolve(Guid.CreateVersion7());

        resolved.Should().BeSameAs(BuiltInActivityCatalogues.All);
    }

    [Fact]
    public void Resolve_Should_Append_Organization_Templates_Without_Changing_BuiltIns()
    {
        var organizationId = Guid.CreateVersion7();
        var extension = CreateTemplate(organizationId);
        var catalogue = new OrganizationActivityCatalogue(organizationId, [extension]);

        var resolved = ActivityCatalogueResolver.Resolve(organizationId, catalogue);

        resolved.Should().HaveCount(BuiltInActivityCatalogues.All.Count + 1);
        resolved.Take(BuiltInActivityCatalogues.All.Count)
            .Should()
            .BeEquivalentTo(BuiltInActivityCatalogues.All, options => options.WithStrictOrdering());
        resolved[^1].Should().BeEquivalentTo(new ActivityTemplateDefinition(
            extension.Id,
            extension.RoleId,
            extension.Title,
            extension.TechSummary,
            extension.PlainSummary));
        BuiltInActivityCatalogues.All.Should().NotContain(template => template.Id == extension.Id);
    }

    [Fact]
    public void Organization_Extensions_Should_Be_Isolated_By_Organization()
    {
        var firstOrganizationId = Guid.CreateVersion7();
        var secondOrganizationId = Guid.CreateVersion7();
        var firstCatalogue = new OrganizationActivityCatalogue(
            firstOrganizationId,
            [CreateTemplate(firstOrganizationId)]);

        var resolved = ActivityCatalogueResolver.Resolve(secondOrganizationId);

        resolved.Should().HaveCount(BuiltInActivityCatalogues.All.Count);
        var act = () => ActivityCatalogueResolver.Resolve(secondOrganizationId, firstCatalogue);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Catalogue_Should_Reject_Empty_Organization_Identifier()
    {
        var act = () => new OrganizationActivityCatalogue(Guid.Empty, []);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Catalogue_Should_Reject_Null_Template_Collection()
    {
        var act = () => new OrganizationActivityCatalogue(Guid.CreateVersion7(), null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Catalogue_Should_Reject_Null_Template_Entries()
    {
        var organizationId = Guid.CreateVersion7();
        var act = () => new OrganizationActivityCatalogue(
            organizationId,
            [null!]);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Catalogue_Should_Defensively_Copy_The_Template_Collection()
    {
        var organizationId = Guid.CreateVersion7();
        var original = CreateTemplate(organizationId);
        var source = new List<OrganizationActivityTemplateDefinition> { original };

        var catalogue = new OrganizationActivityCatalogue(organizationId, source);
        source.Clear();
        source.Add(CreateTemplate(organizationId) with { Id = "organization:replacement" });

        catalogue.Templates.Should().ContainSingle().Which.Should().BeSameAs(original);
    }

    [Fact]
    public void Different_Organizations_May_Use_The_Same_Extension_Identifier()
    {
        var firstOrganizationId = Guid.CreateVersion7();
        var secondOrganizationId = Guid.CreateVersion7();
        const string sharedIdentifier = "organization:custom:maintenance";

        var first = new OrganizationActivityCatalogue(
            firstOrganizationId,
            [CreateTemplate(firstOrganizationId) with { Id = sharedIdentifier }]);
        var second = new OrganizationActivityCatalogue(
            secondOrganizationId,
            [CreateTemplate(secondOrganizationId) with { Id = sharedIdentifier }]);

        first.Templates.Should().ContainSingle().Which.Id.Should().Be(sharedIdentifier);
        second.Templates.Should().ContainSingle().Which.Id.Should().Be(sharedIdentifier);
    }

    [Fact]
    public void Catalogue_Should_Reject_Templates_From_Another_Organization()
    {
        var organizationId = Guid.CreateVersion7();
        var otherOrganizationId = Guid.CreateVersion7();

        var act = () => new OrganizationActivityCatalogue(
            organizationId,
            [CreateTemplate(otherOrganizationId)]);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*belong to the catalogue organization*");
    }

    [Fact]
    public void Catalogue_Should_Reject_Unknown_Role_Identifiers()
    {
        var organizationId = Guid.CreateVersion7();
        var template = CreateTemplate(organizationId) with { RoleId = "unknown-role" };

        var act = () => new OrganizationActivityCatalogue(organizationId, [template]);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*existing built-in role*");
    }

    [Fact]
    public void Catalogue_Should_Reject_BuiltIn_Template_Identifier_Collisions()
    {
        var organizationId = Guid.CreateVersion7();
        var builtIn = BuiltInActivityCatalogues.All[0];
        var template = new OrganizationActivityTemplateDefinition(
            organizationId,
            builtIn.Id,
            builtIn.RoleId,
            "Organization title",
            "Organization technical context",
            "Organization plain context");

        var act = () => new OrganizationActivityCatalogue(organizationId, [template]);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*collides with a built-in template*");
    }

    [Fact]
    public void Catalogue_Should_Reject_Duplicate_Organization_Template_Identifiers()
    {
        var organizationId = Guid.CreateVersion7();
        var template = CreateTemplate(organizationId);

        var act = () => new OrganizationActivityCatalogue(organizationId, [template, template]);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*is duplicated*");
    }

    [Fact]
    public void Catalogue_Should_Reject_Incomplete_Creation_Defaults()
    {
        var organizationId = Guid.CreateVersion7();
        var template = CreateTemplate(organizationId) with { PlainSummary = " " };

        var act = () => new OrganizationActivityCatalogue(organizationId, [template]);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*all creation defaults*");
    }

    [Fact]
    public void Catalogue_Collections_Should_Not_Expose_Mutable_Lists()
    {
        var organizationId = Guid.CreateVersion7();
        var catalogue = new OrganizationActivityCatalogue(
            organizationId,
            [CreateTemplate(organizationId)]);

        catalogue.Templates.Should()
            .NotBeAssignableTo<List<OrganizationActivityTemplateDefinition>>();

        ActivityCatalogueResolver.Resolve(organizationId, catalogue)
            .Should()
            .NotBeAssignableTo<List<ActivityTemplateDefinition>>();
    }

    [Fact]
    public void Resolve_Should_Reject_Empty_Organization_Identifier()
    {
        var act = () => ActivityCatalogueResolver.Resolve(Guid.Empty);

        act.Should().Throw<ArgumentException>();
    }

    private static OrganizationActivityTemplateDefinition CreateTemplate(Guid organizationId)
        => new(
            organizationId,
            $"organization:{organizationId:N}:database-maintenance",
            BuiltInRoles.DatabaseAdministratorId,
            "Review organization database maintenance",
            "Review the organization's database maintenance requirements, operational constraints, and validation evidence.",
            "Review the database maintenance work required by this organization and confirm its safe completion.");
}
