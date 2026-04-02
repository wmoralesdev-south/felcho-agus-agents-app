namespace Shared.Contracts;

public sealed record ExportRequest(
    Guid CustomerId,
    OutputFormat Format,
    PlanDecision? Decision);
