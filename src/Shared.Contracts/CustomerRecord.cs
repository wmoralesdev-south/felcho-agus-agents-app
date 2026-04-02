namespace Shared.Contracts;

public sealed record CustomerRecord(
    Guid Id,
    string DisplayName,
    DateTimeOffset CreatedAtUtc);
