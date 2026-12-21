using System;
using System.Linq;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using Franz.Common.Mediator.Handlers;
using Xunit;

namespace Asclepius.Testing.ArchitecturalReports.Layers;

/// <summary>Enforces CQRS conventions and dependency isolation in the Application layer.</summary>
public sealed class ApplicationLayerComplianceAudit : ArchitecturalAuditBase
{
    [Trait("Category", "ArchitecturalReport")]
    public void Audit_ApplicationLayer_Compliance()
    {
        ExecuteTribunal("Application Layer Compliance Audit", (sb, markViolation) =>
        {
            var prefix = SolutionPrefix;

            ExecuteRule("Assembly Presence", "Application assembly must be present.", () =>
            {
                Assert.NotNull(ApplicationAssembly);
            }, sb, markViolation);

            var commandHandlerRule = ArchRuleDefinition.Classes()
                .That().AreAssignableTo(typeof(ICommandHandler<,>))
                .And().Are(ApplicationLayer)
                .Should().HaveNameEndingWith("CommandHandler")
                .Because("Command handlers must follow CQRS naming conventions.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Command Handlers",
                "Command handlers must implement ICommandHandler and end with CommandHandler.",
                commandHandlerRule,
                sb,
                markViolation);

            var queryHandlerRule = ArchRuleDefinition.Classes()
                .That().AreAssignableTo(typeof(IQueryHandler<,>))
                .And().Are(ApplicationLayer)
                .Should().HaveNameEndingWith("QueryHandler")
                .Because("Query handlers must follow CQRS naming conventions.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Query Handlers",
                "Query handlers must implement IQueryHandler and end with QueryHandler.",
                queryHandlerRule,
                sb,
                markViolation);

            var eventHandlerRule = ArchRuleDefinition.Classes()
                .That().ResideInNamespaceMatching($@"^{prefix}\.Application\.EventHandlers(\..*)?$")
                .Should().ImplementAnyInterfacesThat().HaveFullNameContaining("IEventHandler")
                .OrShould().ImplementAnyInterfacesThat().HaveFullNameContaining("INotificationHandler")
                .AndShould().HaveNameEndingWith("Handler")
                .Because("Application event handlers must use Franz mediator handler contracts.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Event Handlers",
                "Event handlers must implement mediator interfaces and follow naming conventions.",
                eventHandlerRule,
                sb,
                markViolation);

            var isolationRule = ArchRuleDefinition.Types()
                .That().Are(ApplicationLayer)
                .And().DoNotHaveNameMatching(".*<.*>.*")
                .Should().OnlyDependOnTypesThat()
                .ResideInNamespaceMatching(@"^Franz\.Common(\..*)?$")
                .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Contracts(\..*)?$")
                .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Domain(\..*)?$")
                .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Application(\..*)?$")
                .OrShould().ResideInNamespaceMatching(@"^System(\..*)?$")
                .OrShould().ResideInNamespaceMatching(@"^Microsoft(\..*)?$")
                .Because("Application orchestration may depend on Contracts, Domain, Franz.Common, and platform abstractions.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Dependency Isolation",
                "Application must depend only on Domain, Contracts, Franz.Common, and platform abstractions.",
                isolationRule,
                sb,
                markViolation);

            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"🕊️  {prefix}.Application governance check complete.");
        });
    }
}
