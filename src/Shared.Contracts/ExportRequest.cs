namespace Shared.Contracts;

/// <summary>
/// Request to generate an artifact from a prior plan decision (stub for bootstrap).
/// </summary>
public sealed record ExportRequest(
    Guid CustomerId,
    OutputFormat Format,
    PlanDecision? Decision);
