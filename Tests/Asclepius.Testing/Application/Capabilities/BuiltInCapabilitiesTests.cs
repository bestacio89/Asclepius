using Asclepius.Application.Capabilities;
using FluentAssertions;

namespace Asclepius.Testing.Application.Capabilities;

public sealed class BuiltInCapabilitiesTests
{
    [Fact]
    public void All_Should_Expose_Exactly_The_Three_Approved_Capabilities()
    {
        BuiltInCapabilities.All
            .Select(capability => capability.Id)
            .Should()
            .Equal(
                BuiltInCapabilities.ActivityEngineeringFieldsUpdateId,
                BuiltInCapabilities.ActivityDeliveryFieldsUpdateId,
                BuiltInCapabilities.ActivityCompletionSummaryUpdateId);
    }

    [Fact]
    public void All_Should_Contain_Unique_Identifiers_And_Complete_Definitions()
    {
        var capabilities = BuiltInCapabilities.All;

        capabilities.Should().OnlyContain(capability =>
            !string.IsNullOrWhiteSpace(capability.Id) &&
            !string.IsNullOrWhiteSpace(capability.Name) &&
            !string.IsNullOrWhiteSpace(capability.Description));

        capabilities.Select(capability => capability.Id)
            .Should()
            .OnlyHaveUniqueItems();
    }

    [Fact]
    public void Delivery_Capability_Should_Explicitly_Exclude_Decision_Authority()
    {
        var capability = BuiltInCapabilities.All
            .Should()
            .ContainSingle(candidate =>
                candidate.Id == BuiltInCapabilities.ActivityDeliveryFieldsUpdateId)
            .Which;

        capability.Description.Should().Contain("does not grant Decision creation or modification authority");
    }

    [Fact]
    public void Completion_Capability_Should_Require_Separate_Owner_And_Resource_Checks()
    {
        var capability = BuiltInCapabilities.All
            .Should()
            .ContainSingle(candidate =>
                candidate.Id == BuiltInCapabilities.ActivityCompletionSummaryUpdateId)
            .Which;

        capability.Description.Should().Contain("assigned-owner");
        capability.Description.Should().Contain("tenant/resource authorization");
    }

    [Fact]
    public void All_Should_Not_Expose_A_Mutable_Collection()
    {
        BuiltInCapabilities.All.Should().NotBeAssignableTo<List<CapabilityDefinition>>();
    }
}
