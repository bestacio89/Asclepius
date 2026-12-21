using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;

namespace Asclepius.Domain.Entities;

/// <summary>
/// One canonical activity with technical and plain-language projections.
/// Projection-specific updates remain separate so authorization can be enforced at the application boundary.
/// </summary>
public sealed class Activity : ConcurrencyTrackedEntity<Guid>, ITenantEntity
{
    private Activity() { }

    public Activity(
        Guid tenantId,
        Guid workStreamId,
        string title,
        Guid ownerId,
        int priorityRank,
        string techSummary,
        string plainSummary)
        : base(Guid.CreateVersion7())
    {
        TenantId = RequireIdentifier(tenantId, nameof(tenantId));
        WorkStreamId = RequireIdentifier(workStreamId, nameof(workStreamId));
        Title = RequireText(title, nameof(title));
        OwnerId = RequireIdentifier(ownerId, nameof(ownerId));
        PriorityRank = RequirePriority(priorityRank);
        TechSummary = RequireText(techSummary, nameof(techSummary));
        PlainSummary = RequireText(plainSummary, nameof(plainSummary));
        State = ActivityState.Queued;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Guid TenantId { get; set; }
    public Guid WorkStreamId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Guid OwnerId { get; private set; }
    public ActivityState State { get; private set; }
    public int PriorityRank { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public string TechSummary { get; private set; } = string.Empty;
    public string? TechnicalBlocker { get; private set; }
    public string? EvidenceRef { get; private set; }
    public string PlainSummary { get; private set; } = string.Empty;
    public string? PlainCompletionSummary { get; private set; }
    public string? DecisionNeeded { get; private set; }

    public void UpdateTitle(string title)
    {
        Title = RequireText(title, nameof(title));
        Touch();
    }

    public void ReassignOwner(Guid ownerId)
    {
        OwnerId = RequireIdentifier(ownerId, nameof(ownerId));
        Touch();
    }

    public void ChangeState(ActivityState state)
    {
        if (!Enum.IsDefined(state))
            throw new ArgumentOutOfRangeException(nameof(state));

        State = state;
        Touch();
    }

    public void ChangePriority(int priorityRank)
    {
        PriorityRank = RequirePriority(priorityRank);
        Touch();
    }

    public void UpdateTechnicalLens(string techSummary, string? technicalBlocker, string? evidenceRef)
    {
        TechSummary = RequireText(techSummary, nameof(techSummary));
        TechnicalBlocker = NormalizeOptionalText(technicalBlocker);
        EvidenceRef = NormalizeOptionalText(evidenceRef);
        Touch();
    }

    public void UpdatePlainLanguageLens(string plainSummary, string? decisionNeeded)
    {
        PlainSummary = RequireText(plainSummary, nameof(plainSummary));
        DecisionNeeded = NormalizeOptionalText(decisionNeeded);
        Touch();
    }

    /// <summary>
    /// Updates the plain-language account of work actually completed.
    /// This field is optional and does not imply that the Activity is complete or QA-approved.
    /// </summary>
    /// <param name="plainCompletionSummary">A concise, non-technical description of completed work, or null to clear it.</param>
    public void UpdatePlainCompletionSummary(string? plainCompletionSummary)
    {
        PlainCompletionSummary = NormalizeOptionalText(plainCompletionSummary);
        Touch();
    }

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;

    private static Guid RequireIdentifier(Guid value, string parameterName)
        => value != Guid.Empty
            ? value
            : throw new ArgumentException("A non-empty identifier is required.", parameterName);

    private static string RequireText(string value, string parameterName)
        => !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A non-empty value is required.", parameterName);

    private static string? NormalizeOptionalText(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static int RequirePriority(int value)
        => value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Priority rank cannot be negative.");
}
