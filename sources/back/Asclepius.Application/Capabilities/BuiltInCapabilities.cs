namespace Asclepius.Application.Capabilities;

/// <summary>
/// Provides the centrally maintained capability definitions used by built-in role policies.
/// These definitions describe policy vocabulary; they do not enforce authorization.
/// </summary>
public static class BuiltInCapabilities
{
    public const string ActivityEngineeringFieldsUpdateId = "activity.engineering-fields.update";
    public const string ActivityDeliveryFieldsUpdateId = "activity.delivery-fields.update";
    public const string ActivityCompletionSummaryUpdateId = "activity.completion-summary.update";

    private static readonly IReadOnlyList<CapabilityDefinition> Definitions =
        Array.AsReadOnly<CapabilityDefinition>(
        [
            new(
                ActivityEngineeringFieldsUpdateId,
                "Update engineering fields",
                "Permits an eligible role to request updates to Activity engineering-owned fields: technical summary, technical blocker, evidence reference, and engineering-owned state."),
            new(
                ActivityDeliveryFieldsUpdateId,
                "Update delivery fields",
                "Permits an eligible role to request updates to Activity delivery-facing fields: priority rank, plain-language summary, and decision-needed description. It does not grant Decision creation or modification authority."),
            new(
                ActivityCompletionSummaryUpdateId,
                "Update completion summary",
                "Permits an eligible role to report a factual plain-language description of work completed on an Activity, subject to assigned-owner and tenant/resource authorization checks.")
        ]);

    /// <summary>Gets the immutable built-in capability definitions in canonical order.</summary>
    public static IReadOnlyList<CapabilityDefinition> All => Definitions;
}
