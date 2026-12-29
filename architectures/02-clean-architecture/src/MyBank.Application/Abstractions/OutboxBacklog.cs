namespace MyBank.Application.Abstractions;

/// <param name="OldestCreatedAt">Instante do evento pendente mais antigo; nulo com a fila vazia.</param>
public sealed record OutboxBacklog(int PendingEvents, DateTimeOffset? OldestCreatedAt);
