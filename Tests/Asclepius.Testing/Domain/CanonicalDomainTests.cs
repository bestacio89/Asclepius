using Asclepius.Domain.Entities;
using FluentAssertions;
using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;
using Xunit;

namespace Asclepius.Testing.Domain;

public sealed class CanonicalDomainTests
{
    [Fact]
    public void DomainAssembly_ShouldContainExactlyFourCanonicalEntities()
    {
        var entityTypes = typeof(WorkStream).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } &&
                           type.Namespace == typeof(WorkStream).Namespace &&
                           type != typeof(WorkStream).Assembly.GetType("System.Object"))
            .Where(type => type.BaseType is not null &&
                           IsFranzEntity(type))
            .Select(type => type.Name)
            .Order()
            .ToArray();

        entityTypes.Should().Equal(
            nameof(Activity),
            nameof(CheckInDelta),
            nameof(Decision),
            nameof(WorkStream));
    }

    [Fact]
    public void CanonicalEntities_ShouldBeTenantScoped()
    {
        var entityTypes = new[]
        {
            typeof(WorkStream),
            typeof(Activity),
            typeof(Decision),
            typeof(CheckInDelta)
        };

        entityTypes.Should().OnlyContain(type => typeof(ITenantEntity).IsAssignableFrom(type));
    }

    [Fact]
    public void WorkStreamAndActivity_ShouldUseFrameworkConcurrencyTracking()
    {
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(WorkStream)).Should().BeTrue();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(Activity)).Should().BeTrue();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(Decision)).Should().BeFalse();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(CheckInDelta)).Should().BeFalse();
    }

    [Fact]
    public void WorkStream_ShouldValidateAndNormalizeRequiredFields()
    {
        var stream = new WorkStream(
            Guid.CreateVersion7(),
            "  Diagnostics Platform  ",
            "  Deliver reliable diagnostic software  ",
            Guid.CreateVersion7(),
            3);

        stream.Name.Should().Be("Diagnostics Platform");
        stream.PlainObjective.Should().Be("Deliver reliable diagnostic software");
        stream.PriorityRank.Should().Be(3);
        stream.IsArchived.Should().BeFalse();

        stream.Archive();
        stream.IsArchived.Should().BeTrue();

        stream.Restore();
        stream.IsArchived.Should().BeFalse();
    }

    [Fact]
    public void WorkStream_ShouldRejectNegativePriority()
    {
        var action = () => new WorkStream(
            Guid.CreateVersion7(),
            "Stream",
            "Objective",
            Guid.CreateVersion7(),
            -1);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Activity_ShouldKeepTechnicalAndPlainLanguageLensesOnOneRecord()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Validate device integration",
            Guid.CreateVersion7(),
            2);

        var initialUpdatedAt = activity.UpdatedAt;

        activity.UpdateTechnicalLens(
            "Protocol adapter integration is implemented.",
            "Awaiting hardware-in-the-loop validation.",
            "evidence://validation/run-42");

        activity.UpdatePlainLanguageLens(
            "The integration is implemented; final device validation remains.",
            "QA to confirm the validation slot.");

        activity.ChangeState(ActivityState.Blocked);

        activity.TechSummary.Should().Be("Protocol adapter integration is implemented.");
        activity.TechnicalBlocker.Should().Be("Awaiting hardware-in-the-loop validation.");
        activity.EvidenceRef.Should().Be("evidence://validation/run-42");
        activity.PlainSummary.Should().Be("The integration is implemented; final device validation remains.");
        activity.DecisionNeeded.Should().Be("QA to confirm the validation slot.");
        activity.State.Should().Be(ActivityState.Blocked);
        activity.UpdatedAt.Should().BeOnOrAfter(initialUpdatedAt);
    }

    [Fact]
    public void Activity_ShouldNormalizeEmptyOptionalLensValuesToNull()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Activity",
            Guid.CreateVersion7(),
            0);

        activity.UpdateTechnicalLens("Summary", "  ", null);
        activity.UpdatePlainLanguageLens("Plain summary", " ");

        activity.TechnicalBlocker.Should().BeNull();
        activity.EvidenceRef.Should().BeNull();
        activity.DecisionNeeded.Should().BeNull();
    }

    [Fact]
    public void Activity_ShouldRejectUndefinedState()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Activity",
            Guid.CreateVersion7(),
            0);

        var action = () => activity.ChangeState((ActivityState)999);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Decision_ShouldCaptureAnImmutableDecisionRecord()
    {
        var decidedAt = DateTimeOffset.UtcNow;
        var decision = new Decision(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            null,
            "Adopt validated transport",
            "The existing transport meets the integration requirements.",
            "Proceed with the validated transport.",
            Guid.CreateVersion7(),
            decidedAt);

        decision.Title.Should().Be("Adopt validated transport");
        decision.DecidedAt.Should().Be(decidedAt);
        typeof(Decision).GetProperty(nameof(Decision.Outcome))!
            .SetMethod!.IsPublic.Should().BeFalse();
    }

    [Fact]
    public void CheckInDelta_ShouldCaptureAnImmutableAppendOrientedRecord()
    {
        var createdAt = DateTimeOffset.UtcNow;
        var delta = new CheckInDelta(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Completed adapter implementation.",
            "Hardware validation remains blocked.",
            "Run the validation suite.",
            createdAt);

        delta.WhatMoved.Should().Be("Completed adapter implementation.");
        delta.WhatsStuck.Should().Be("Hardware validation remains blocked.");
        delta.Next24Hours.Should().Be("Run the validation suite.");
        delta.CreatedAt.Should().Be(createdAt);
        typeof(CheckInDelta).GetProperty(nameof(CheckInDelta.WhatMoved))!
            .SetMethod!.IsPublic.Should().BeFalse();
    }

    private static bool IsFranzEntity(Type type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType &&
                current.GetGenericTypeDefinition() == typeof(Entity<>))
                return true;
        }

        return false;
    }
}
