namespace Asclepius.Application.Roles;

/// <summary>
/// Provides the centrally maintained baseline role definitions.
/// Organization-specific roles are extensions and must not replace these definitions.
/// </summary>
public static class BuiltInRoles
{
    public const string DatabaseAdministratorId = "database-administrator";
    public const string DevOpsEngineerId = "devops-engineer";
    public const string FrontendDeveloperId = "frontend-developer";
    public const string BackendDeveloperId = "backend-developer";
    public const string FullstackDeveloperId = "fullstack-developer";
    public const string AiEngineerId = "ai-engineer";
    public const string QaEngineerId = "qa-engineer";
    public const string SoftwareArchitectId = "software-architect";
    public const string ProjectManagerId = "project-manager";

    private static readonly IReadOnlyList<RoleDefinition> Definitions =
        Array.AsReadOnly<RoleDefinition>(
        [
            new(
                DatabaseAdministratorId,
                "Database Administrator",
                "Owns database schema quality, migrations, data integrity, backup and recovery, retention, and database performance."),
            new(
                DevOpsEngineerId,
                "DevOps Engineer",
                "Owns delivery automation, deployment workflows, infrastructure, runtime configuration, and operational observability."),
            new(
                FrontendDeveloperId,
                "Frontend Developer",
                "Owns user-interface implementation, accessibility, responsive behavior, frontend performance, API integration, and frontend verification."),
            new(
                BackendDeveloperId,
                "Backend Developer",
                "Owns service and API implementation, application logic, persistence, integrations, backend performance, and backend verification."),
            new(
                FullstackDeveloperId,
                "Fullstack Developer",
                "Owns end-to-end implementation across frontend and backend boundaries, including contract alignment and integration verification."),
            new(
                AiEngineerId,
                "AI Engineer",
                "Owns AI model integration, inference workflows, evaluation, datasets, model performance, monitoring, and output safety validation."),
            new(
                QaEngineerId,
                "QA Engineer",
                "Owns verification strategy, test execution, regression coverage, evidence review, and quality-gate assessment."),
            new(
                SoftwareArchitectId,
                "Software Architect",
                "Owns architectural direction, technical decisions, design validation, cross-team technical dependencies, and architecture risks."),
            new(
                ProjectManagerId,
                "Project Manager",
                "Owns integrated project and technical-project management, including delivery planning, technical dependencies, delivery and technical risks, scope coordination, progress reporting, decision requests, stakeholder alignment, impediment resolution, and release readiness.")
        ]);

    /// <summary>
    /// Gets the immutable baseline role definitions in their canonical display order.
    /// </summary>
    public static IReadOnlyList<RoleDefinition> All => Definitions;
}
