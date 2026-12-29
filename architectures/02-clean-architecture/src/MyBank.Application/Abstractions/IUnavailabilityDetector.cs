namespace MyBank.Application.Abstractions;

/// <summary>Reconhece uma falha passageira do armazenamento sem que quem pergunta saiba qual é o banco.</summary>
public interface IUnavailabilityDetector
{
    /// <summary>Banco fora do ar ou sobrecarregado: nada foi confirmado e vale tentar de novo.</summary>
    bool IsUnavailable(Exception exception);
}
