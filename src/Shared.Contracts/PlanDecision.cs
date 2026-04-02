namespace Shared.Contracts;

public sealed record PlanDecision(
    Guid CustomerId,
    string PlanCode,
    bool IsEligible,
    IReadOnlyList<string> MatchedRules);
