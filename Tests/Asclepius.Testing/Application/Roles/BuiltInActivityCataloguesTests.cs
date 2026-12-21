using Asclepius.Application.Roles;
using FluentAssertions;

namespace Asclepius.Testing.Application.Roles;

public sealed class BuiltInActivityCataloguesTests
{
    [Fact]
    public void All_Should_Provide_Templates_For_Every_BuiltIn_Role()
    {
        var templatesByRole = BuiltInRoles.All
            .Select(role => BuiltInActivityCatalogues.GetForRole(role.Id))
            .ToArray();

        templatesByRole.Should().OnlyContain(templates => templates.Count > 0);
    }

    [Fact]
    public void All_Should_Contain_Unique_Identifiers_And_Complete_Defaults()
    {
        var templates = BuiltInActivityCatalogues.All;

        templates.Should().NotBeEmpty();
        templates.Should().OnlyContain(template =>
            !string.IsNullOrWhiteSpace(template.Id) &&
            !string.IsNullOrWhiteSpace(template.RoleId) &&
            !string.IsNullOrWhiteSpace(template.Title) &&
            !string.IsNullOrWhiteSpace(template.TechSummary) &&
            !string.IsNullOrWhiteSpace(template.PlainSummary));

        templates.Select(template => template.Id).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Every_Template_Should_Reference_A_Canonical_BuiltIn_Role()
    {
        var roleIds = BuiltInRoles.All.Select(role => role.Id).ToHashSet(StringComparer.Ordinal);

        BuiltInActivityCatalogues.All.Should().OnlyContain(template => roleIds.Contains(template.RoleId));
    }

    [Fact]
    public void GetForRole_Should_Return_Only_Templates_For_The_Requested_Role()
    {
        var templates = BuiltInActivityCatalogues.GetForRole(BuiltInRoles.DatabaseAdministratorId);

        templates.Should().NotBeEmpty();
        templates.Should().OnlyContain(template => template.RoleId == BuiltInRoles.DatabaseAdministratorId);
    }

    [Fact]
    public void GetForRole_Should_Return_An_Empty_Collection_For_Unknown_Role()
    {
        BuiltInActivityCatalogues.GetForRole("organization-specific-role").Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GetForRole_Should_Reject_Blank_Role_Identifiers(string? roleId)
    {
        var act = () => BuiltInActivityCatalogues.GetForRole(roleId!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Catalogue_Collections_Should_Not_Expose_Mutable_Lists()
    {
        BuiltInActivityCatalogues.All.Should().NotBeAssignableTo<List<ActivityTemplateDefinition>>();

        foreach (var role in BuiltInRoles.All)
        {
            BuiltInActivityCatalogues.GetForRole(role.Id)
                .Should()
                .NotBeAssignableTo<List<ActivityTemplateDefinition>>();
        }
    }

    [Fact]
    public void Templates_Should_Contain_Only_Creation_Defaults()
    {
        typeof(ActivityTemplateDefinition)
            .GetProperties()
            .Select(property => property.Name)
            .Should()
            .BeEquivalentTo(
                nameof(ActivityTemplateDefinition.Id),
                nameof(ActivityTemplateDefinition.RoleId),
                nameof(ActivityTemplateDefinition.Title),
                nameof(ActivityTemplateDefinition.TechSummary),
                nameof(ActivityTemplateDefinition.PlainSummary));
    }
}
