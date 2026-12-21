using Asclepius.Testing.ArchitectureTests;
using System.Diagnostics;
using System.Text;
using Xunit;

namespace Asclepius.Testing.ArchitecturalReports;

public sealed class ArchitectureComplianceReport
{
    private sealed record AuditResult(
        string Name,
        TimeSpan Duration,
        bool Passed,
        string? Error);

    [Trait("Category", "ArchitecturalReport")]
    [Fact(DisplayName = "Architecture Compliance Report — Unified Compliance Summary")]
    public void Generate_Compliance_Summary()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var api = new ApiArchitectureTests();
        var application = new ApplicationArchitectureTests();
        var contracts = new ContractsArchitectureTests();
        var domain = new DomainArchitectureTests();
        var persistence = new PersistenceArchitectureTests();
        var sourceStructure = new SourceFileStructureTests();
        var catalogueCapability = new CatalogueCapabilityArchitectureTests();

        // This is the authoritative CI inventory. Each delegate points to the same
        // test method that developers can run independently with Category=Architecture.
        var audits = new (string Name, Action Execute)[]
        {
            ("API — assembly existence", api.Api_Assembly_Should_Exist),
            ("API — controller conventions", api.Controllers_AreLocatedCorrectly),
            ("API — dependency to contracts", api.DependencyToContractsExists),

            ("Application — assembly existence", application.Application_Assembly_Should_Exist),
            ("Application — command handlers", application.CommandHandlers_Should_Implement_ICommandHandler_And_Follow_Naming),
            ("Application — query handlers", application.QueryHandlers_Should_Implement_IQueryHandler_And_Follow_Naming),
            ("Application — notification handlers", application.NotificationHandlers_Should_Implement_INotificationHandler_And_Follow_Naming),
            ("Application — domain events and handlers", application.EventHandlers_Should_Implement_IEventHandler_And_Match_DomainEvents),
            ("Application — dependency boundaries", application.ApplicationLayer_Should_Depend_Only_On_Allowed_Namespaces),

            ("Contracts — assembly existence", contracts.Contracts_Assembly_Should_Exist),
            ("Contracts — query naming", contracts.QueryNameConventionIsCorrect),
            ("Contracts — command naming", contracts.CommandNameConventionIsCorrect),
            ("Contracts — DTO naming", contracts.DtosNameConvetionIsCorrect),
            ("Contracts — infrastructure interface lifetimes", contracts.Infraestructure_Interfaces_Follow_Rules),
            ("Contracts — persistence interface rules", contracts.Persistence_Interfaces_Follow_Rules),
            ("Contracts — custom persistence interface rules", contracts.CustomPersistenceInterfaces_Follow_Rules),
            ("Contracts — DTO immutability", contracts.Dtos_Must_Be_Immutable_Or_Records),

            ("Domain — canonical entity inventory", domain.Domain_ShouldExposeExactlyTheFourCanonicalEntities),
            ("Domain — tenant scoping", domain.AllCanonicalEntities_ShouldBeTenantScoped),
            ("Domain — optimistic concurrency", domain.OnlyMutableCoordinationRecords_ShouldUseOptimisticConcurrency),

            ("Persistence — assembly existence", persistence.PersistenceAssemblyExistence),
            ("Persistence — assembly dependencies", persistence.PersistenceAssemblyDependencies),
            ("Persistence — dependency boundaries", persistence.PersistenceLayerDependencies_AreCorrect),
            ("Persistence — repository implementations", persistence.RepositoryImplementationsExist),

            ("Source — one top-level type per file", sourceStructure.SourceFiles_ShouldContainOneTopLevelTypeWithMatchingFilename),

            ("Catalogue/Capability — Contracts dependency boundary", catalogueCapability.Contracts_Assembly_Should_Not_Reference_Application_Or_Domain),
            ("Catalogue/Capability — shared contract ownership", catalogueCapability.Shared_Catalogue_Response_Types_Should_Be_Owned_By_Contracts_Assembly),
            ("Catalogue/Capability — Application metadata ownership", catalogueCapability.Catalogue_And_Capability_Metadata_Should_Be_Owned_By_Application_Assembly)
        };

        const int expectedAuditCount = 28;
        Assert.Equal(expectedAuditCount, audits.Length);

        // Verify that the report runner treats a thrown architectural failure as a failure.
        // This probe is deliberately excluded from the displayed audit inventory.
        var failureProbe = RunAudit(
            "Failure propagation self-check",
            static () => throw new InvalidOperationException("Expected report-runner failure probe."));

        Assert.False(
            AreAllChecksPassing(new[] { failureProbe }),
            "A failed audit must make the consolidated architecture gate fail.");

        var results = audits.Select(audit => RunAudit(audit.Name, audit.Execute)).ToArray();
        var failed = results.Count(result => !result.Passed);

        var report = new StringBuilder();
        report.AppendLine("===============================================================");
        report.AppendLine("             ASCLEPIUS ARCHITECTURE COMPLIANCE REPORT");
        report.AppendLine("===============================================================");
        report.AppendLine($"Session: {DateTimeOffset.UtcNow:O}");
        report.AppendLine($"Checks executed: {results.Length}");
        report.AppendLine();

        report.AppendLine("Check                                      | Result | Duration | Details");
        report.AppendLine("-------------------------------------------|--------|----------|--------");

        foreach (var result in results)
        {
            var status = result.Passed ? "PASS" : "FAIL";
            var details = result.Error is null ? string.Empty : result.Error.ReplaceLineEndings(" ");
            report.AppendLine(
                $"{result.Name,-43} | {status,-6} | {result.Duration.TotalMilliseconds,7:F0}ms | {details}");
        }

        report.AppendLine("-------------------------------------------|--------|----------|--------");
        report.AppendLine($"RESULT: {results.Length - failed} passed, {failed} failed.");

        Console.WriteLine(report.ToString());

        Assert.True(
            AreAllChecksPassing(results),
            $"The consolidated architecture report found {failed} failing check(s): " +
            string.Join("; ", results.Where(result => !result.Passed).Select(result => result.Name)));
    }

    private static bool AreAllChecksPassing(IEnumerable<AuditResult> results)
        => results.All(result => result.Passed);

    private static AuditResult RunAudit(string name, Action execute)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            execute();
            stopwatch.Stop();
            return new AuditResult(name, stopwatch.Elapsed, true, null);
        }
        catch (Exception exception)
        {
            stopwatch.Stop();
            return new AuditResult(name, stopwatch.Elapsed, false, exception.Message);
        }
    }
}
