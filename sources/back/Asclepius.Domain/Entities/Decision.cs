using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;

namespace Asclepius.Domain.Entities;

/// <summary>An immutable, tenant-scoped decision record.</summary>
public sealed class Decision : Entity<Guid>, ITenantEntity
{
    private Decision() { }

    public Decision(
        Guid tenantId,
        Guid workStreamId,
        Guid? activityId,
        string title,
        string context,
        string outcome,
        Guid decidedBy,
        DateTimeOffset decidedAt)
        : base(Guid.CreateVersion7())
    {
        TenantId = RequireIdentifier(tenantId, nameof(tenantId));
        WorkStreamId = RequireIdentifier(workStreamId, nameof(workStreamId));
        ActivityId = activityId is null ? null : RequireIdentifier(activityId.Value, nameof(activityId));
        Title = RequireText(title, nameof(title));
        Context = RequireText(context, nameof(context));
        Outcome = RequireText(outcome, nameof(outcome));
        DecidedBy = RequireIdentifier(decidedBy, nameof(decidedBy));
        DecidedAt = decidedAt != default
            ? decidedAt
            : throw new ArgumentOutOfRangeException(nameof(decidedAt));
    }

    public Guid TenantId { get; set; }
    public Guid WorkStreamId { get; private set; }
    public Guid? ActivityId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Context { get; private set; } = string.Empty;
    public string Outcome { get; private set; } = string.Empty;
    public Guid DecidedBy { get; private set; }
    public DateTimeOffset DecidedAt { get; private set; }

    private static Guid RequireIdentifier(Guid value, string parameterName)
        => value != Guid.Empty
            ? value
            : throw new ArgumentException("A non-empty identifier is required.", parameterName);

    private static string RequireText(string value, string parameterName)
        => !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A non-empty value is required.", parameterName);
}
