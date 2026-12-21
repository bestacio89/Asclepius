using System;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Asclepius.Testing.ArchitecturalReports.Layers;

/// <summary>Enforces API controller conventions and dependency isolation.</summary>
public sealed class ApiLayerComplianceAudit : ArchitecturalAuditBase
{
    [Trait("Category", "ArchitecturalReport")]
    public void Audit_ApiLayer_Compliance()
    {
        ExecuteTribunal("API Layer Compliance Audit", (sb, markViolation) =>
        {
            var prefix = SolutionPrefix;

            ExecuteRule("Assembly Presence", "API assembly must be detected.", () =>
            {
                Assert.NotNull(ApiAssembly);
            }, sb, markViolation);

            var controllerNamingRule = ArchRuleDefinition
                .Classes()
                .That().ResideInNamespaceMatching($@"^{prefix}\.API(\..*)?$")
                .And().HaveNameEndingWith("Controller")
                .Should().BeAssignableTo(typeof(ControllerBase))
                .AndShould().ResideInNamespaceMatching($@"^{prefix}\.API\.Controllers(\..*)?$")
                .Because("Controllers must reside in API.Controllers and derive from ControllerBase.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Controller Conventions",
                "Controllers must follow naming and inheritance standards when present.",
                controllerNamingRule,
                sb,
                markViolation);

            var isolationRule = ArchRuleDefinition
                .Classes()
                .That().HaveNameEndingWith("Controller")
                .Should().OnlyDependOnTypesThat()
                .ResideInNamespaceMatching($@"^{prefix}\.Contracts(\..*)?$")
                .OrShould().ResideInNamespaceMatching(@"^Franz\.Common(\..*)?$")
                .OrShould().ResideInNamespaceMatching(@"^System(\..*)?$")
                .OrShould().ResideInNamespaceMatching(@"^Microsoft(\..*)?$")
                .OrShould().ResideInNamespaceMatching($@"^{prefix}\.API(\..*)?$")
                .Because("Controllers are entry points and must not bypass the Application layer.")
                .WithoutRequiringPositiveResults();

            ExecuteRule(
                "Dependency Isolation",
                "Controllers must not bypass the Application layer.",
                isolationRule,
                sb,
                markViolation);

            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"🕊️  {prefix}.API audit processing complete.");
        });
    }
}
