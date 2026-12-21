using Asclepius.Application.Roles;
using FluentAssertions;

namespace Asclepius.Testing.Application.Roles;

public sealed class BuiltInRolesTests
{
    [Fact]
    public void All_Should_Expose_The_Nine_Canonical_BuiltIn_Roles()
    {
        BuiltInRoles.All
            .Select(role => role.Id)
            .Should()
            .Equal(
                BuiltInRoles.DatabaseAdministratorId,
                BuiltInRoles.DevOpsEngineerId,
                BuiltInRoles.FrontendDeveloperId,
                BuiltInRoles.BackendDeveloperId,
                BuiltInRoles.FullstackDeveloperId,
                BuiltInRoles.AiEngineerId,
                BuiltInRoles.QaEngineerId,
                BuiltInRoles.SoftwareArchitectId,
                BuiltInRoles.ProjectManagerId);
    }

    [Fact]
    public void All_Should_Contain_Only_Unique_NonBlank_Identifiers()
    {
        var roles = BuiltInRoles.All;

        roles.Should().OnlyContain(role =>
            !string.IsNullOrWhiteSpace(role.Id) &&
            !string.IsNullOrWhiteSpace(role.Name) &&
            !string.IsNullOrWhiteSpace(role.Description));

        roles.Select(role => role.Id)
            .Should()
            .OnlyHaveUniqueItems();
    }

    [Fact]
    public void Project_Manager_Should_Represent_Combined_Project_And_Technical_Project_Management()
    {
        var role = BuiltInRoles.All
            .Should()
            .ContainSingle(candidate => candidate.Id == BuiltInRoles.ProjectManagerId)
            .Which;

        role.Name.Should().Be("Project Manager");
        role.Description.Should().Contain("technical-project management");
        role.Description.Should().Contain("delivery planning");
        role.Description.Should().Contain("technical dependencies");
    }

    [Fact]
    public void Software_Architect_And_Project_Manager_Should_Remain_Separate_Roles()
    {
        BuiltInRoles.SoftwareArchitectId
            .Should()
            .NotBe(BuiltInRoles.ProjectManagerId);

        BuiltInRoles.All
            .Select(role => role.Id)
            .Should()
            .Contain(BuiltInRoles.SoftwareArchitectId)
            .And.Contain(BuiltInRoles.ProjectManagerId);
    }

    [Fact]
    public void All_Should_Not_Expose_A_Mutable_Collection()
    {
        var roles = BuiltInRoles.All;

        roles.Should().BeAssignableTo<IReadOnlyList<RoleDefinition>>();
        roles.Should().NotBeAssignableTo<List<RoleDefinition>>();
    }
}
