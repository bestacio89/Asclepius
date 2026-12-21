using Asclepius.Domain.Entities;
using FluentAssertions;
using Franz.Common.Business.Domain;
using Franz.Common.MultiTenancy;

namespace Asclepius.Testing.ArchitectureTests;

/// <summary>Enforces Asclepius's canonical four-entity domain boundary.</summary>
[Trait("Category", "Architecture")]
public sealed class DomainArchitectureTests
{
    [Fact]
    public void Domain_ShouldExposeExactlyTheFourCanonicalEntities()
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
    public void AllCanonicalEntities_ShouldBeTenantScoped()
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
    public void OnlyMutableCoordinationRecords_ShouldUseOptimisticConcurrency()
    {
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(WorkStream)).Should().BeTrue();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(Activity)).Should().BeTrue();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(Decision)).Should().BeFalse();
        typeof(ConcurrencyTrackedEntity<Guid>).IsAssignableFrom(typeof(CheckInDelta)).Should().BeFalse();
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
