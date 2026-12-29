namespace MyBank.Application.Accounts;

public sealed record OpenAccountInput(string? OwnerId, decimal InitialBalance);
