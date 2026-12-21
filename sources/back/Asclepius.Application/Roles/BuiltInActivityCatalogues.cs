namespace Asclepius.Application.Roles;

/// <summary>
/// Provides centrally maintained activity-creation defaults for every built-in role.
/// Organization-specific additions must extend this baseline without replacing its identifiers.
/// </summary>
public static class BuiltInActivityCatalogues
{
    private static readonly ActivityTemplateDefinition[] Definitions =
    [
        // Database Administrator
        new("database-administrator.schema-change-review", BuiltInRoles.DatabaseAdministratorId, "Review database schema change",
            "Assess affected entities and relationships, migration ordering, compatibility, rollback strategy, and tenant-isolation implications.",
            "Review the database change before implementation so that data structure changes remain safe, compatible, and recoverable."),
        new("database-administrator.migration-readiness", BuiltInRoles.DatabaseAdministratorId, "Validate database migration readiness",
            "Inspect migration operations, data transformations, constraints, indexes, execution characteristics, and deployment sequencing.",
            "Confirm that the database update can be applied safely and that existing information will remain consistent."),
        new("database-administrator.data-integrity-validation", BuiltInRoles.DatabaseAdministratorId, "Validate data integrity",
            "Define and execute checks for relational integrity, uniqueness, required values, tenant boundaries, and expected data invariants.",
            "Verify that stored information is complete, consistent, and isolated to the correct organization."),
        new("database-administrator.backup-restore-verification", BuiltInRoles.DatabaseAdministratorId, "Verify backup and restore procedure",
            "Review backup coverage, retention configuration, restore instructions, recovery objectives, and evidence from a controlled restore exercise.",
            "Check that the data can be recovered when needed and that the recovery process meets the agreed requirements."),

        // DevOps Engineer
        new("devops-engineer.pipeline-reliability", BuiltInRoles.DevOpsEngineerId, "Improve CI/CD pipeline reliability",
            "Inspect workflow stages, dependency caching, artifact provenance, failure handling, environment parity, and repeatability of build and test execution.",
            "Make automated build and delivery checks reliable so that teams can identify problems before release."),
        new("devops-engineer.deployment-readiness", BuiltInRoles.DevOpsEngineerId, "Prepare deployment workflow",
            "Validate deployment sequencing, environment prerequisites, configuration injection, health checks, rollback behavior, and release artifact traceability.",
            "Prepare a controlled deployment process with clear checks and a safe recovery path."),
        new("devops-engineer.runtime-configuration", BuiltInRoles.DevOpsEngineerId, "Review runtime configuration",
            "Validate environment-specific settings, secret references, service dependencies, resource limits, and configuration drift controls.",
            "Ensure that each environment runs with the correct configuration without exposing sensitive settings."),
        new("devops-engineer.operational-observability", BuiltInRoles.DevOpsEngineerId, "Establish operational observability",
            "Assess structured logs, metrics, traces, health signals, alert thresholds, correlation identifiers, and diagnostic coverage.",
            "Make service health and operational problems visible so that teams can detect and investigate them."),

        // Frontend Developer
        new("frontend-developer.responsive-ui", BuiltInRoles.FrontendDeveloperId, "Implement responsive user interface",
            "Implement the agreed UI behavior across supported viewport sizes, preserving component boundaries, state handling, and interaction consistency.",
            "Deliver an interface that remains usable and consistent across the supported screen sizes."),
        new("frontend-developer.accessibility-conformance", BuiltInRoles.FrontendDeveloperId, "Implement accessibility requirements",
            "Apply semantic markup, keyboard interaction, focus management, accessible naming, contrast requirements, and assistive-technology feedback.",
            "Ensure that users can navigate and understand the interface using different interaction and accessibility tools."),
        new("frontend-developer.api-integration", BuiltInRoles.FrontendDeveloperId, "Integrate frontend with API contract",
            "Implement typed client interactions against the approved API contract, including loading, validation, error, cancellation, and concurrency responses.",
            "Connect the interface to backend services and handle normal responses and failures clearly."),
        new("frontend-developer.frontend-regression", BuiltInRoles.FrontendDeveloperId, "Verify frontend behavior",
            "Add or update component and interaction tests for rendering, state transitions, validation, accessibility behavior, and regression-sensitive flows.",
            "Check that the interface continues to behave correctly after the change."),

        // Backend Developer
        new("backend-developer.api-contract", BuiltInRoles.BackendDeveloperId, "Implement backend API contract",
            "Implement the approved request and response contract with validation, explicit error semantics, authorization boundaries, and compatibility behavior.",
            "Provide the service operations required by the feature with predictable inputs, outputs, and errors."),
        new("backend-developer.business-rules", BuiltInRoles.BackendDeveloperId, "Implement application business rules",
            "Implement the use case and domain interactions while preserving invariants, ownership boundaries, and Franz.Common mediator conventions.",
            "Implement the rules that determine how the requested operation should work."),
        new("backend-developer.persistence-integrity", BuiltInRoles.BackendDeveloperId, "Implement persistence behavior",
            "Implement EF Core persistence mappings and queries with tenant-qualified relationships, soft-delete behavior, and optimistic concurrency where required.",
            "Store and retrieve the feature's information without compromising tenant isolation or data consistency."),
        new("backend-developer.service-integration", BuiltInRoles.BackendDeveloperId, "Verify backend service integration",
            "Validate service-to-service contracts, failure propagation, cancellation, retry boundaries, idempotency, and integration test coverage.",
            "Confirm that backend components work together and handle dependency failures predictably."),

        // Fullstack Developer
        new("fullstack-developer.end-to-end-feature", BuiltInRoles.FullstackDeveloperId, "Deliver end-to-end feature",
            "Implement coordinated frontend and backend behavior against approved contracts, including persistence integration and end-to-end verification.",
            "Deliver the complete feature across the interface and service layers as one coherent unit of work."),
        new("fullstack-developer.contract-alignment", BuiltInRoles.FullstackDeveloperId, "Align frontend and backend contracts",
            "Review shared DTOs, serialization, validation semantics, error contracts, and version compatibility across client and server boundaries.",
            "Ensure that the interface and backend agree on the information exchanged and how failures are represented."),
        new("fullstack-developer.cross-layer-error-handling", BuiltInRoles.FullstackDeveloperId, "Implement cross-layer error handling",
            "Trace validation and operational failures across UI, API, application, and persistence layers; preserve diagnostics without leaking sensitive details.",
            "Make errors understandable to users and diagnosable by the team across the complete feature."),
        new("fullstack-developer.end-to-end-regression", BuiltInRoles.FullstackDeveloperId, "Verify end-to-end feature behavior",
            "Exercise integrated workflows across UI, API, application logic, and persistence, including failure paths and regression-sensitive scenarios.",
            "Verify that the complete user workflow works correctly, including expected failure cases."),

        // AI Engineer
        new("ai-engineer.model-integration", BuiltInRoles.AiEngineerId, "Integrate AI model capability",
            "Integrate the approved model endpoint or runtime behind an explicit adapter, with bounded timeouts, cancellation, configuration, and failure semantics.",
            "Connect the application to the selected AI capability without coupling core business logic to a specific provider."),
        new("ai-engineer.inference-pipeline", BuiltInRoles.AiEngineerId, "Implement inference workflow",
            "Implement input preparation, inference orchestration, output parsing, validation, resource limits, and traceable failure handling.",
            "Build the processing flow that turns an approved input into a validated model result."),
        new("ai-engineer.model-evaluation", BuiltInRoles.AiEngineerId, "Evaluate model behavior",
            "Define representative evaluation data and acceptance criteria; measure quality, stability, latency, and regression against the approved baseline.",
            "Measure whether the model produces results that meet the team's agreed quality and performance expectations."),
        new("ai-engineer.output-safety", BuiltInRoles.AiEngineerId, "Validate AI output safety",
            "Assess output validation, unsafe or unsupported content handling, data exposure risks, human review requirements, and auditable evaluation evidence.",
            "Check that AI-generated results are appropriately validated and that unsafe or unsupported outputs are handled."),

        // QA Engineer
        new("qa-engineer.verification-strategy", BuiltInRoles.QaEngineerId, "Define verification strategy",
            "Translate requirements and identified risks into a test strategy covering functional behavior, boundaries, integration, regression, and required evidence.",
            "Define how the change will be checked and what evidence is needed before it can be considered ready."),
        new("qa-engineer.functional-regression", BuiltInRoles.QaEngineerId, "Execute functional and regression tests",
            "Execute approved test cases, record actual outcomes, investigate deviations, and maintain traceability to requirements and risks.",
            "Run the required checks and record whether the feature behaves as expected."),
        new("qa-engineer.test-evidence-review", BuiltInRoles.QaEngineerId, "Review test evidence",
            "Assess test results, logs, artifacts, environment details, reproducibility, and traceability for completeness and relevance.",
            "Review the available test evidence and identify gaps that prevent a reliable quality assessment."),
        new("qa-engineer.release-quality-gate", BuiltInRoles.QaEngineerId, "Assess release quality gate",
            "Evaluate verification completion, unresolved defects, risk acceptance, evidence sufficiency, and defined release criteria; record the assessment.",
            "Determine whether the required quality checks are complete and clearly report any remaining release concerns."),

        // Software Architect
        new("software-architect.architecture-impact", BuiltInRoles.SoftwareArchitectId, "Assess architecture impact",
            "Evaluate proposed changes against system boundaries, dependency direction, quality attributes, integration constraints, and established architecture decisions.",
            "Assess how the change affects the overall system design and whether it respects agreed technical boundaries."),
        new("software-architect.technical-decision", BuiltInRoles.SoftwareArchitectId, "Prepare technical decision",
            "Document decision context, constraints, viable options, consequences, evidence, and recommendation for the appropriate decision authority.",
            "Prepare a clear technical decision with its context, alternatives, and expected consequences."),
        new("software-architect.cross-team-dependencies", BuiltInRoles.SoftwareArchitectId, "Resolve cross-team technical dependencies",
            "Map affected components and teams, identify contract and sequencing dependencies, and coordinate technical resolution or escalation.",
            "Identify technical dependencies between teams and coordinate their resolution before they block delivery."),
        new("software-architect.design-conformance", BuiltInRoles.SoftwareArchitectId, "Review design conformance",
            "Review implementation evidence against approved architecture decisions, security constraints, integration contracts, and documented non-functional requirements.",
            "Check that the delivered design follows the agreed architecture and required technical constraints."),

        // Project Manager (combined PM and TPM responsibilities)
        new("project-manager.delivery-plan", BuiltInRoles.ProjectManagerId, "Maintain delivery plan",
            "Coordinate scope, milestones, sequencing, ownership, dependencies, and progress signals into a current delivery plan.",
            "Keep the delivery plan current so that teams and stakeholders share the same view of scope, ownership, and expected progress."),
        new("project-manager.technical-dependency-coordination", BuiltInRoles.ProjectManagerId, "Coordinate technical dependencies",
            "Track cross-team technical prerequisites, interface readiness, sequencing constraints, dependency owners, and resolution dates.",
            "Coordinate technical work between teams so that dependencies are identified and resolved before they delay delivery."),
        new("project-manager.delivery-risk-review", BuiltInRoles.ProjectManagerId, "Review delivery and technical risks",
            "Consolidate delivery and engineering risks, assess impact and likelihood, identify mitigation owners, and track escalation decisions.",
            "Make delivery risks visible, assign mitigation actions, and escalate issues that threaten the agreed outcome."),
        new("project-manager.scope-change-assessment", BuiltInRoles.ProjectManagerId, "Assess scope change",
            "Evaluate requested scope changes for delivery impact, technical dependencies, quality implications, sequencing, and required stakeholder decisions.",
            "Clarify what a requested change means for delivery, dependencies, and commitments before accepting it."),
        new("project-manager.release-readiness", BuiltInRoles.ProjectManagerId, "Coordinate release readiness",
            "Consolidate QA status, technical risks, deployment readiness, unresolved decisions, stakeholder communication, and release criteria.",
            "Coordinate the final readiness view so that release decisions are based on current quality and delivery information.")
    ];

    private static readonly IReadOnlyList<ActivityTemplateDefinition> ReadOnlyDefinitions =
        Array.AsReadOnly(Definitions);

    /// <summary>Gets all built-in activity templates in canonical display order.</summary>
    public static IReadOnlyList<ActivityTemplateDefinition> All => ReadOnlyDefinitions;

    /// <summary>
    /// Gets built-in templates for a role. Unknown non-empty identifiers return an empty collection.
    /// </summary>
    /// <param name="roleId">Stable built-in role identifier.</param>
    /// <returns>An immutable collection of templates for the requested role.</returns>
    /// <exception cref="ArgumentException">The role identifier is null, empty, or whitespace.</exception>
    public static IReadOnlyList<ActivityTemplateDefinition> GetForRole(string roleId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roleId);

        var matches = Array.FindAll(
            Definitions,
            definition => string.Equals(definition.RoleId, roleId, StringComparison.Ordinal));

        return Array.AsReadOnly(matches);
    }
}
