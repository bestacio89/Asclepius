using Asclepius.Application.Capabilities;
using Asclepius.Application.Roles;
using FluentAssertions;

namespace Asclepius.Testing.Application.Capabilities;

public sealed class BuiltInRoleCapabilityPoliciesTests
{
    [Fact]
    public void Every_BuiltIn_Role_Should_Have_Exactly_Its_Approved_Capability_Grants()
    {
        var expected = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [BuiltInRoles.DatabaseAdministratorId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.DevOpsEngineerId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.FrontendDeveloperId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.BackendDeveloperId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.FullstackDeveloperId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.AiEngineerId] =
            [
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.QaEngineerId] =
            [
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.SoftwareArchitectId] =
            [
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ],
            [BuiltInRoles.ProjectManagerId] =
            [
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId
            ]
        };

        BuiltInRoles.All.Select(role => role.Id).Should().BeEquivalentTo(expected.Keys);
        BuiltInRoleCapabilityPolicies.All.Should().HaveCount(expected.Values.Sum(grants => grants.Length));

        foreach (var (roleId, expectedCapabilityIds) in expected)
        {
            BuiltInRoleCapabilityPolicies.GetForRole(roleId)
                .Select(grant => grant.CapabilityId)
                .Should()
                .Equal(expectedCapabilityIds);
        }
    }

    [Fact]
    public void Every_Grant_Should_Reference_An_Existing_BuiltIn_Role_And_Capability()
    {
        var roleIds = BuiltInRoles.All.Select(role => role.Id).ToHashSet(StringComparer.Ordinal);
        var capabilityIds = BuiltInCapabilities.All
            .Select(capability => capability.Id)
            .ToHashSet(StringComparer.Ordinal);

        BuiltInRoleCapabilityPolicies.All.Should().OnlyContain(grant =>
            roleIds.Contains(grant.RoleId) &&
            capabilityIds.Contains(grant.CapabilityId));
    }

    [Fact]
    public void Policy_Should_Not_Contain_Decision_Creation_Or_Modification_Capabilities()
    {
        BuiltInCapabilities.All
            .Select(capability => capability.Id)
            .Should()
            .NotContain(id => id.StartsWith("decision.", StringComparison.Ordinal));

        BuiltInRoleCapabilityPolicies.All
            .Select(grant => grant.CapabilityId)
            .Should()
            .NotContain(id => id.StartsWith("decision.", StringComparison.Ordinal));
    }

    [Fact]
    public void Qa_Engineer_Should_Not_Receive_Engineering_Field_Or_Delivery_Field_Grants()
    {
        BuiltInRoleCapabilityPolicies.GetForRole(BuiltInRoles.QaEngineerId)
            .Select(grant => grant.CapabilityId)
            .Should()
            .Equal(BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void Architect_And_Project_Manager_Should_Receive_Delivery_And_Completion_Capabilities_Only()
    {
        var resolved = BuiltInRoleCapabilityPolicies.ResolveForRoles(
        [
            BuiltInRoles.SoftwareArchitectId,
            BuiltInRoles.ProjectManagerId
        ]);

        resolved.Select(capability => capability.Id)
            .Should()
            .Equal(
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void Mixed_Known_And_Unknown_Roles_Should_Resolve_Only_Known_Grants()
    {
        var resolved = BuiltInRoleCapabilityPolicies.ResolveForRoles(
        [
            "unknown-role",
            BuiltInRoles.SoftwareArchitectId,
            "another-unknown-role"
        ]);

        resolved.Select(capability => capability.Id)
            .Should()
            .Equal(
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void GetForRole_Should_Return_Empty_For_Unknown_Role()
    {
        BuiltInRoleCapabilityPolicies.GetForRole("unknown-role").Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GetForRole_Should_Reject_Blank_Role_Identifiers(string? roleId)
    {
        var act = () => BuiltInRoleCapabilityPolicies.GetForRole(roleId!);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ResolveForRoles_Should_Combine_Multiple_Roles_Without_Duplicates()
    {
        var resolved = BuiltInRoleCapabilityPolicies.ResolveForRoles(
        [
            BuiltInRoles.BackendDeveloperId,
            BuiltInRoles.QaEngineerId,
            BuiltInRoles.BackendDeveloperId
        ]);

        resolved.Select(capability => capability.Id)
            .Should()
            .Equal(
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void ResolveForRoles_Should_Return_Capabilities_In_Canonical_Order()
    {
        var resolved = BuiltInRoleCapabilityPolicies.ResolveForRoles(
        [
            BuiltInRoles.ProjectManagerId,
            BuiltInRoles.BackendDeveloperId
        ]);

        resolved.Select(capability => capability.Id)
            .Should()
            .Equal(
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void ResolveForRoles_Should_Return_Empty_For_Unknown_Or_Empty_Role_Sets()
    {
        BuiltInRoleCapabilityPolicies.ResolveForRoles(["unknown-role"]).Should().BeEmpty();
        BuiltInRoleCapabilityPolicies.ResolveForRoles([]).Should().BeEmpty();
    }

    [Fact]
    public void ResolveForRoles_Should_Reject_Null_Or_Blank_Role_Identifiers()
    {
        var nullCollection = () => BuiltInRoleCapabilityPolicies.ResolveForRoles(null!);
        var blankRole = () => BuiltInRoleCapabilityPolicies.ResolveForRoles([" "]);

        nullCollection.Should().Throw<ArgumentNullException>();
        blankRole.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Policy_Collections_Should_Not_Expose_Mutable_Lists()
    {
        BuiltInRoleCapabilityPolicies.All.Should().NotBeAssignableTo<List<RoleCapabilityGrant>>();

        foreach (var role in BuiltInRoles.All)
        {
            BuiltInRoleCapabilityPolicies.GetForRole(role.Id)
                .Should()
                .NotBeAssignableTo<List<RoleCapabilityGrant>>();
        }

        BuiltInRoleCapabilityPolicies.ResolveForRoles([BuiltInRoles.BackendDeveloperId])
            .Should()
            .NotBeAssignableTo<List<CapabilityDefinition>>();
    }
}
