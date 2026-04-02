namespace Shared.Contracts;

/// <summary>
/// Represents customer data processed by the ingestion agent (stub for bootstrap).
/// </summary>
public sealed record CustomerRecord(
    Guid Id,
    string DisplayName,
    DateTimeOffset CreatedAtUtc);
