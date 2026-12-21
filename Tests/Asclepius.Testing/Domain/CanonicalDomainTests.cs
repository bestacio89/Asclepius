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
                           type.Namespace == typeof(WorkStream).Namespace)
            .Where(IsFranzEntity)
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
    public void Activity_ShouldRequireBothLensSummariesAtCreation()
    {
        var tenantId = Guid.CreateVersion7();
        var workStreamId = Guid.CreateVersion7();
        var ownerId = Guid.CreateVersion7();

        var missingTechnicalSummary = () => new Activity(
            tenantId,
            workStreamId,
            "Activity",
            ownerId,
            0,
            " ",
            "Plain summary");

        var missingPlainSummary = () => new Activity(
            tenantId,
            workStreamId,
            "Activity",
            ownerId,
            0,
            "Technical summary",
            " ");

        missingTechnicalSummary.Should().Throw<ArgumentException>()
            .WithParameterName("techSummary");
        missingPlainSummary.Should().Throw<ArgumentException>()
            .WithParameterName("plainSummary");
    }

    [Fact]
    public void Activity_ShouldKeepTechnicalAndPlainLanguageLensesOnOneRecord()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Validate device integration",
            Guid.CreateVersion7(),
            2,
            "Protocol adapter implementation is underway.",
            "The device integration is being prepared for validation.");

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
            0,
            "Initial technical summary",
            "Initial plain summary");

        activity.UpdateTechnicalLens("Summary", "  ", null);
        activity.UpdatePlainLanguageLens("Plain summary", " ");

        activity.TechnicalBlocker.Should().BeNull();
        activity.EvidenceRef.Should().BeNull();
        activity.DecisionNeeded.Should().BeNull();
    }

    [Fact]
    public void Activity_ShouldAllowOptionalPlainCompletionSummaryWithoutChangingState()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Implement backup verification",
            Guid.CreateVersion7(),
            0,
            "Implement restore verification against the configured backup policy.",
            "Prepare the database backup and recovery check.");

        activity.State.Should().Be(ActivityState.Queued);
        activity.PlainCompletionSummary.Should().BeNull();

        activity.UpdatePlainCompletionSummary(
            "Added a check that confirms the latest database backup can be restored.");

        activity.PlainCompletionSummary.Should()
            .Be("Added a check that confirms the latest database backup can be restored.");
        activity.State.Should().Be(ActivityState.Queued);
    }

    [Fact]
    public void Activity_ShouldNormalizeAndAllowClearingPlainCompletionSummary()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Activity",
            Guid.CreateVersion7(),
            0,
            "Technical summary",
            "Plain summary");

        activity.UpdatePlainCompletionSummary("  Completed the database recovery check.  ");
        activity.PlainCompletionSummary.Should().Be("Completed the database recovery check.");

        activity.UpdatePlainCompletionSummary("  ");
        activity.PlainCompletionSummary.Should().BeNull();

        activity.UpdatePlainCompletionSummary("Completed the check.");
        activity.UpdatePlainCompletionSummary(null);
        activity.PlainCompletionSummary.Should().BeNull();
    }

    [Fact]
    public void Activity_ShouldRejectUndefinedState()
    {
        var activity = new Activity(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "Activity",
            Guid.CreateVersion7(),
            0,
            "Technical summary",
            "Plain summary");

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
            .GetSetMethod(nonPublic: true)!.IsPublic.Should().BeFalse();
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
            .GetSetMethod(nonPublic: true)!.IsPublic.Should().BeFalse();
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
