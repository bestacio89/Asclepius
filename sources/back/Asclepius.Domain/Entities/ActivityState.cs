namespace Asclepius.Domain.Entities;

/// <summary>Canonical lifecycle state shared by both Activity projections.</summary>
public enum ActivityState
{
    Queued = 0,
    InProgress = 1,
    Blocked = 2,
    Paused = 3,
    Done = 4
}
