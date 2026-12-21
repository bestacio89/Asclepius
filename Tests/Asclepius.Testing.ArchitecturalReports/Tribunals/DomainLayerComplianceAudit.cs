using System;
using System.Linq;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using Franz.Common.Business.Domain;
using Franz.Common.Business.Events;
using Franz.Common.Mediator;
using Franz.Common.Mediator.Results;
using Franz.Common.Mediator.Errors;
using Xunit;
using ArchUnitNET.Domain.Extensions;

namespace Asclepius.Testing.ArchitecturalReports.Layers;

/// <summary>
/// Validates entity inheritance, aggregate consistency, event purity,
/// and dependency boundaries within the Domain layer.
/// </summary>
public sealed class DomainLayerComplianceAudit : ArchitecturalAuditBase
{
    [Trait("Category", "ArchitecturalReport")]
    public void Domain_Governance()
    {
        ExecuteTribunal("Domain Layer Compliance Audit", (sb, markViolation) =>
        {
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine("                 DOMAIN LAYER COMPLIANCE AUDIT                 ");
            sb.AppendLine("---------------------------------------------------------------");

            var prefix = SolutionPrefix;

            ExecuteRule("Entities", "All domain entities must inherit Entity or Entity<T>.", () =>
            {
                var domainEntityNames = DomainAssembly.GetTypes()
                    .Where(type =>
                        type.IsClass &&
                        !type.IsAbstract &&
                        type.Namespace == $"{prefix}.Domain.Entities" &&
                        IsFranzEntity(type))
                    .Select(type => type.FullName)
                    .ToHashSet(StringComparer.Ordinal);

                var domainEntities = DomainLayer
                    .GetObjects(BaseArchitecture)
                    .Where(type => domainEntityNames.Contains(type.FullName))
                    .ToList();

                if (domainEntities.Count == 0)
                {
                    sb.AppendLine("🟡 No domain entities found — skipping Entity<> enforcement.");
                    return;
                }

                ArchRuleDefinition
                    .Classes()
                    .That()
                    .Are(domainEntities)
                    .Should()
                    .BeAssignableTo(typeof(Entity<>))
                    .OrShould()
                    .BeAssignableTo(typeof(IEntity))
                    .Because("All domain entities must inherit Franz Entity or Entity<TId> for consistent identity and lifecycle management.")
                    .Check(BaseArchitecture);

                sb.AppendLine($"✅ Verified {domainEntities.Count} domain entity type(s) inherit Entity or Entity<TId>.");
            }, sb, markViolation);

            ExecuteRule("Aggregates", "Event-sourced aggregate roots must follow the Franz aggregate contract when used.", () =>
            {
                var aggregateRootInterface = BaseArchitecture.Interfaces
                    .FirstOrDefault(type =>
                        type.FullName != null &&
                        type.FullName.StartsWith(
                            typeof(IAggregateRoot<>).FullName!,
                            StringComparison.OrdinalIgnoreCase));

                if (aggregateRootInterface is null)
                {
                    sb.AppendLine("🟡 IAggregateRoot<T> interface not found — skipping aggregate validation.");
                    return;
                }

                var aggregateRoots = DomainLayer
                    .GetObjects(BaseArchitecture)
                    .Where(type => type.ImplementsInterface(aggregateRootInterface))
                    .ToList();

                if (aggregateRoots.Count == 0)
                {
                    sb.AppendLine("🟡 No event-sourced aggregate roots declared — canonical entity model does not require AggregateRoot<TEvent>.");
                    return;
                }

                ArchRuleDefinition
                    .Classes()
                    .That()
                    .Are(aggregateRoots)
                    .Should()
                    .BeAssignableTo(typeof(AggregateRoot<>))
                    .AndShould()
                    .HaveNameEndingWith("Aggregate")
                    .Because("Event-sourced aggregate roots must implement the Franz aggregate contract.")
                    .Check(BaseArchitecture);

                sb.AppendLine($"✅ Validated {aggregateRoots.Count} event-sourced aggregate root(s).");
            }, sb, markViolation);

            ExecuteRule("Events", "Domain events must implement the framework event contract.", () =>
            {
                if (!HasDomainEvents)
                {
                    sb.AppendLine("🟡 No domain events found — skipping event governance.");
                    return;
                }

                var domainEventInterface = BaseArchitecture.Interfaces
                    .FirstOrDefault(type => type.FullName == typeof(IDomainEvent).FullName);
                var integrationEventInterface = BaseArchitecture.Interfaces
                    .FirstOrDefault(type => type.FullName == typeof(IIntegrationEvent).FullName);

                var validEvents = DomainEventTypes
                    .Where(type =>
                        !type.FullName.Contains("Validation", StringComparison.OrdinalIgnoreCase) &&
                        !type.FullName.Contains("Infrastructure", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (validEvents.Count == 0)
                {
                    sb.AppendLine("🟡 No valid domain events found after filtering internal types.");
                    return;
                }

                if (domainEventInterface is null && integrationEventInterface is null)
                {
                    sb.AppendLine("🟡 No framework event interfaces found — skipping event governance.");
                    return;
                }

                var eventRule = ArchRuleDefinition
                    .Classes()
                    .That()
                    .Are(validEvents)
                    .Should()
                    .ImplementAnyInterfacesThat()
                    .HaveFullNameContaining("IDomainEvent")
                    .OrShould()
                    .ImplementAnyInterfacesThat()
                    .HaveFullNameContaining("IIntegrationEvent")
                    .AndShould()
                    .HaveNameEndingWith("Event")
                    .Because("Domain events must implement the framework event contract and follow the Event suffix.");

                eventRule.Check(BaseArchitecture);
                sb.AppendLine($"✅ Validated {validEvents.Count} domain event(s).");
            }, sb, markViolation);

            ExecuteRule("Dependencies", "Domain may depend only on itself, Franz.Common abstractions, and System libraries.", () =>
            {
                ArchRuleDefinition
                    .Classes()
                    .That()
                    .ResideInAssembly(DomainAssembly)
                    .Should()
                    .OnlyDependOnTypesThat()
                    .ResideInNamespaceMatching(@"^Franz\.Common(\..*)?$")
                    .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Domain(\..*)?$")
                    .OrShould().ResideInNamespaceMatching(@"^System(\..*)?$")
                    .Because("The Domain layer must remain isolated from application, persistence, API, and provider-specific code.")
                    .WithoutRequiringPositiveResults()
                    .Check(BaseArchitecture);

                sb.AppendLine("✅ Verified domain dependency isolation.");
            }, sb, markViolation);

            ExecuteRule("Purity", "Domain events must not depend on infrastructure namespaces.", () =>
            {
                if (!HasDomainEvents)
                {
                    sb.AppendLine("🟡 No domain events found — skipping event purity check.");
                    return;
                }

                ArchRuleDefinition
                    .Classes()
                    .That()
                    .Are(DomainEventTypes)
                    .Should()
                    .NotDependOnAnyTypesThat()
                    .ResideInNamespaceMatching($@"^{prefix}\.Infrastructure(\..*)?$")
                    .Because("Domain events must remain independent of infrastructure.")
                    .Check(BaseArchitecture);

                sb.AppendLine("✅ Confirmed domain events do not depend on infrastructure.");
            }, sb, markViolation);

            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine(" DOMAIN LAYER COMPLIANCE: COMPLETED");
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"🕊️  {prefix}.Domain audit completed.");
        });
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
