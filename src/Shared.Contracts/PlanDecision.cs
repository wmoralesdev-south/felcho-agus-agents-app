namespace Shared.Contracts;

/// <summary>
/// Result of plan eligibility analysis from the fame agent (stub for bootstrap).
/// </summary>
public sealed record PlanDecision(
    Guid CustomerId,
    string PlanCode,
    bool IsEligible,
    IReadOnlyList<string> MatchedRules);
