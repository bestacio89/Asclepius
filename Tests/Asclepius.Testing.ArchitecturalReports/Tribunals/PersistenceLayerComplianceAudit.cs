using System;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using Xunit;

namespace Asclepius.Testing.ArchitecturalReports.Layers;

/// <summary>Validates persistence dependencies and isolation.</summary>
public sealed class PersistenceLayerComplianceAudit : ArchitecturalAuditBase
{
    private static Assembly[] LoadAssembliesWithPattern(string assemblyPattern)
        => AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => Regex.IsMatch(
                assembly.FullName ?? string.Empty,
                assemblyPattern,
                RegexOptions.IgnoreCase))
            .ToArray();

    [Trait("Category", "ArchitecturalReport")]
    public void Persistence_Governance()
    {
        ExecuteTribunal("Persistence Tribunal", (sb, markViolation) =>
        {
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine("              PERSISTENCE LAYER COMPLIANCE AUDIT               ");
            sb.AppendLine("---------------------------------------------------------------");

            ExecuteRule("Assembly", "Persistence assembly must be present.", () =>
            {
                Assert.NotNull(PersistenceAssembly);
            }, sb, markViolation);

            ExecuteRule("Repositories", "Repository implementations must implement their contracts when present.", () =>
            {
                var repositoryTypes = LoadAssembliesWithPattern(@".*\.Persistence(?:,|$)")
                    .SelectMany(assembly => assembly.GetTypes())
                    .Where(type =>
                        type.IsClass &&
                        !type.IsAbstract &&
                        type.Name.EndsWith("Repository", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (repositoryTypes.Count == 0)
                {
                    sb.AppendLine("🟡 No repository implementations declared — valid for the domain-foundation checkpoint.");
                    return;
                }

                var missingContracts = repositoryTypes
                    .Where(type => !type.GetInterfaces().Any(contract =>
                        contract.Name.EndsWith("Repository", StringComparison.Ordinal)))
                    .ToArray();

                if (missingContracts.Length > 0)
                {
                    foreach (var type in missingContracts)
                        sb.AppendLine($"🚨 [Repositories] {type.Name} has no repository contract.");

                    markViolation();
                    return;
                }

                sb.AppendLine($"✅ Verified {repositoryTypes.Count} repository implementation(s).");
            }, sb, markViolation);

            ExecuteRule("Assembly Dependencies", "Persistence must reference the Domain assembly.", () =>
            {
                var referencedAssemblies = PersistenceAssembly!
                    .GetReferencedAssemblies()
                    .Select(assembly => assembly.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                if (!referencedAssemblies.Contains($"{SolutionPrefix}.Domain"))
                {
                    sb.AppendLine("🚨 Persistence does not reference the canonical Domain assembly.");
                    markViolation();
                    return;
                }

                sb.AppendLine("✅ Persistence references the canonical Domain assembly.");
            }, sb, markViolation);

            ExecuteRule("Dependencies", "Persistence may depend only on Franz abstractions, Domain, and platform libraries.", () =>
            {
                var prefix = SolutionPrefix;

                ArchRuleDefinition
                    .Classes()
                    .That()
                    .ResideInAssembly(PersistenceAssembly)
                    .And()
                    .DoNotHaveNameEndingWith("FranzMediatorGeneratedRegistration")
                    .Should()
                    .OnlyDependOnTypesThat()
                    .ResideInNamespaceMatching(@"^Franz\.Common(\..*)?$")
                    .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Domain(\..*)?$")
                    .OrShould().ResideInNamespaceMatching($@"^{prefix}\.Persistence(\..*)?$")
                    .OrShould().ResideInNamespaceMatching(@"^Microsoft(\..*)?$")
                    .OrShould().ResideInNamespaceMatching(@"^System(\..*)?$")
                    .Because("Persistence must remain isolated from API and Application.")
                    .WithoutRequiringPositiveResults()
                    .Check(BaseArchitecture);

                sb.AppendLine("✅ Verified persistence dependency isolation.");
            }, sb, markViolation);

            ExecuteRule("Isolation", "Persistence must not depend on API or Application.", () =>
            {
                var prefix = SolutionPrefix;

                ArchRuleDefinition
                    .Classes()
                    .That()
                    .ResideInAssembly(PersistenceAssembly)
                    .And()
                    .DoNotHaveNameEndingWith("FranzMediatorGeneratedRegistration")
                    .Should()
                    .NotDependOnAnyTypesThat()
                    .ResideInNamespaceMatching($@"^{prefix}\.API(\..*)?$")
                    .AndShould()
                    .NotDependOnAnyTypesThat()
                    .ResideInNamespaceMatching($@"^{prefix}\.Application(\..*)?$")
                    .Because("Persistence must remain isolated from API and Application.")
                    .Check(BaseArchitecture);

                sb.AppendLine("✅ Confirmed persistence isolation from upper layers.");
            }, sb, markViolation);

            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine(" PERSISTENCE LAYER COMPLIANCE: COMPLETED");
            sb.AppendLine("---------------------------------------------------------------");
        });
    }
}
