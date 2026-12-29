namespace MyBank.Application.Abstractions;

/// <summary>Relógio único do sistema. Com várias instâncias da API, o relógio de cada máquina não serve para ordenar lançamentos.</summary>
public interface IClock
{
    Task<DateTimeOffset> UtcNowAsync(CancellationToken ct);
}
