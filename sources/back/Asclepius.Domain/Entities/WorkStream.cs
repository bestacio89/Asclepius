using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;

namespace Asclepius.Domain.Entities;

/// <summary>A tenant-scoped stream of coordinated delivery work.</summary>
public sealed class WorkStream : ConcurrencyTrackedEntity<Guid>, ITenantEntity
{
    private WorkStream() { }

    public WorkStream(
        Guid tenantId,
        string name,
        string plainObjective,
        Guid ownerId,
        int priorityRank)
        : base(Guid.CreateVersion7())
    {
        TenantId = RequireIdentifier(tenantId, nameof(tenantId));
        Name = RequireText(name, nameof(name));
        PlainObjective = RequireText(plainObjective, nameof(plainObjective));
        OwnerId = RequireIdentifier(ownerId, nameof(ownerId));
        PriorityRank = RequirePriority(priorityRank);
    }

    public Guid TenantId { get; set; }
    public string Name { get; private set; } = string.Empty;
    public string PlainObjective { get; private set; } = string.Empty;
    public Guid OwnerId { get; private set; }
    public int PriorityRank { get; private set; }
    public bool IsArchived { get; private set; }

    public void UpdateDefinition(string name, string plainObjective)
    {
        Name = RequireText(name, nameof(name));
        PlainObjective = RequireText(plainObjective, nameof(plainObjective));
    }

    public void ReassignOwner(Guid ownerId)
        => OwnerId = RequireIdentifier(ownerId, nameof(ownerId));

    public void ChangePriority(int priorityRank)
        => PriorityRank = RequirePriority(priorityRank);

    public void Archive() => IsArchived = true;

    public void Restore() => IsArchived = false;

    private static Guid RequireIdentifier(Guid value, string parameterName)
        => value != Guid.Empty
            ? value
            : throw new ArgumentException("A non-empty identifier is required.", parameterName);

    private static string RequireText(string value, string parameterName)
        => !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A non-empty value is required.", parameterName);

    private static int RequirePriority(int value)
        => value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Priority rank cannot be negative.");
}
