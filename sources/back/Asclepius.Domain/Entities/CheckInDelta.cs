using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;

namespace Asclepius.Domain.Entities;

/// <summary>An immutable, append-only check-in delta for an Activity.</summary>
public sealed class CheckInDelta : Entity<Guid>, ITenantEntity
{
    private CheckInDelta() { }

    public CheckInDelta(
        Guid tenantId,
        Guid activityId,
        Guid authorId,
        string whatMoved,
        string whatsStuck,
        string next24Hours,
        DateTimeOffset createdAt)
        : base(Guid.CreateVersion7())
    {
        TenantId = RequireIdentifier(tenantId, nameof(tenantId));
        ActivityId = RequireIdentifier(activityId, nameof(activityId));
        AuthorId = RequireIdentifier(authorId, nameof(authorId));
        WhatMoved = RequireText(whatMoved, nameof(whatMoved));
        WhatsStuck = RequireText(whatsStuck, nameof(whatsStuck));
        Next24Hours = RequireText(next24Hours, nameof(next24Hours));
        CreatedAt = createdAt != default
            ? createdAt
            : throw new ArgumentOutOfRangeException(nameof(createdAt));
    }

    public Guid TenantId { get; set; }
    public Guid ActivityId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string WhatMoved { get; private set; } = string.Empty;
    public string WhatsStuck { get; private set; } = string.Empty;
    public string Next24Hours { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private static Guid RequireIdentifier(Guid value, string parameterName)
        => value != Guid.Empty
            ? value
            : throw new ArgumentException("A non-empty identifier is required.", parameterName);

    private static string RequireText(string value, string parameterName)
        => !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A non-empty value is required.", parameterName);
}
