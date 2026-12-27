# Architecture Labs

O mesmo sistema, construído com diferentes arquiteturas.

Comparar arquiteturas é difícil quando cada exemplo resolve um problema diferente. Aqui o problema é sempre o mesmo, o **MyBank**: contas, lançamentos imutáveis, saldo histórico e consolidação diária. As regras e a API principal não mudam. Muda a forma de construir, e é isso que dá para comparar.

**.NET 10 · ASP.NET Core Minimal APIs · EF Core · PostgreSQL · xUnit · Testcontainers**

As regras de negócio e a API estão em [docs/mybank-domain.md](docs/mybank-domain.md).

## Exemplos

| Exemplo | A pergunta que responde |
|---|---|
| [01 · Monólito em Camadas](architectures/01-layered-monolith) | Qual é o jeito mais simples que ainda é correto? **Comece aqui** |

Cada exemplo é um projeto completo: tem solução, `docker-compose`, testes, README e um ADR com prós, contras e quando usar.

O projeto está em construção, e os exemplos entram um de cada vez. O Monólito em Camadas serve de referência para os próximos.

## Como executar

Com o .NET 10 SDK e o Docker:

```bash
cd architectures/01-layered-monolith
dotnet test MyBank.slnx                       # sobe os próprios containers

docker compose up -d
dotnet run --project src/MyBank.Api           # http://localhost:5013/scalar
dotnet run --project src/MyBank.Worker        # em outro terminal
```

## Uso de IA

O código deste projeto foi escrito com IA, sob a minha direção.

A IA acelera a entrega, mas não substitui um bom profissional: alguém precisa dar as diretrizes certas, avaliar o resultado e corrigir o rumo.

## Licença

[MIT](LICENSE): pode usar, copiar e adaptar, mantendo o aviso de autoria.
