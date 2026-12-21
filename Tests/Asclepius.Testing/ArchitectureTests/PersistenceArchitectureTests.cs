using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Asclepius.Testing.ArchitectureTests;

public sealed class PersistenceArchitectureTests : BaseArchitectureTest
{
    private static Assembly[] LoadAssembliesWithPattern(string assemblyPattern)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => Regex.IsMatch(assembly.FullName ?? string.Empty, assemblyPattern))
            .ToArray();
    }

    [Fact]
    public void PersistenceAssemblyExistence() => Assert.NotNull(PersistenceAssembly);

    [Fact]
    public void PersistenceAssemblyDependencies()
    {
        var persistenceAssembly = PersistenceAssembly
            ?? throw new InvalidOperationException("Persistence assembly was not loaded.");

        var referencedAssemblies = persistenceAssembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.Contains("Asclepius.Domain", referencedAssemblies);
        Assert.Contains("Asclepius.Contracts", referencedAssemblies);
    }

    [Fact]
    public void PersistenceLayerDependencies_AreCorrect()
    {
        ReportArchitectureContext();

        ArchRuleDefinition
            .Classes()
            .That()
            .ResideInAssembly(PersistenceAssembly)
            // Franz 3.0 emits this composition-only source-generated type
            // into the consuming assembly. It is registration glue, not persistence logic.
            .And()
            .DoNotHaveNameEndingWith("FranzMediatorGeneratedRegistration")
            .Should()
            .OnlyDependOnTypesThat()
            .ResideInNamespaceMatching("Franz\\.Common\\..*")
            .OrShould().ResideInNamespaceMatching("Microsoft\\..*")
            .OrShould().ResideInNamespaceMatching("Asclepius\\.Contracts(\\..*)?")
            .OrShould().ResideInNamespaceMatching("Asclepius\\.Domain(\\..*)?")
            .OrShould().ResideInNamespaceMatching("Asclepius\\.Persistence(\\..*)?")
            .OrShould().ResideInNamespaceMatching("System(\\..*)?")
            .Because("Persistence must depend only on Franz framework abstractions, domain/contracts, its own implementation, and platform libraries.")
            .WithoutRequiringPositiveResults()
            .Check(BaseArchitecture);
    }

    [Fact]
    public void RepositoryImplementationsExist()
    {
        var persistenceTypes = LoadAssembliesWithPattern(@".*\.Persistence(?:,|$)")
            .SelectMany(assembly => assembly.GetTypes());

        foreach (var type in persistenceTypes.Where(type =>
                     type.Name.EndsWith("Repository", StringComparison.Ordinal) &&
                     type.IsClass && !type.IsAbstract))
        {
            var repositoryInterface = type.GetInterfaces()
                .FirstOrDefault(interf => interf.Name.EndsWith("Repository", StringComparison.Ordinal));

            Assert.NotNull(repositoryInterface);
        }
    }
}
