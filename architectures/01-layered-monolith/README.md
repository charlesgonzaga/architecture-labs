# 01 · Monólito em Camadas

Um sistema, um banco e poucas camadas, cada uma usando só a de baixo. O compilador garante essa ordem. É a **referência** do repositório: os outros exemplos partem deste e mudam só o que a arquitetura deles pede.

> Mesmo domínio e mesma API dos outros exemplos: veja [as regras do MyBank](../../docs/mybank-domain.md).

## A ideia em um desenho

```mermaid
flowchart LR
    Client([Cliente]) --> Api[MyBank.Api] --> Core[MyBank.Core<br/>LedgerService, consolidação, EF Core] --> Domain[MyBank.Domain<br/>regras puras]
    Worker[MyBank.Worker] --> Core
    Core --> DB[(PostgreSQL)]
```

## Estrutura

```text
src/
├── MyBank.Domain/       entidades, LedgerRules e erros; nenhum pacote
├── MyBank.Core/
│   ├── Ledger/          LedgerService (lançamentos) e DailyBalanceProjector (consolidação)
│   └── Persistence/     MyBankDbContext, mapeamentos e migrations
├── MyBank.Api/          endpoints, autenticação e erros HTTP
└── MyBank.Worker/       consolidação em segundo plano
```

## O caminho de um lançamento

1. O endpoint chama `LedgerService.RegisterEntryAsync`.
2. O serviço valida com `LedgerRules`, abre a transação e trava a conta.
3. Repetição da mesma chave devolve o lançamento original.
4. Lançamento, saldo e evento da outbox são confirmados juntos.
5. O worker soma o evento à consolidação do dia. Se ele parar, os lançamentos continuam.

## Por onde começar a ler

1. `Core/Ledger/LedgerService.cs`: o fluxo inteiro em um método.
2. `Domain/LedgerRules.cs`: todas as regras, como funções puras.
3. `Core/Ledger/DailyBalanceProjector.cs`: a consolidação em um único comando SQL.

## Como executar

Precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download) e do Docker.

```bash
docker compose up -d
dotnet run --project src/MyBank.Api      # http://localhost:5013/scalar
dotnet run --project src/MyBank.Worker   # em outro terminal, depois da API
```

A API cria as tabelas ao subir em Development. O arquivo [`MyBank.Api.http`](src/MyBank.Api/MyBank.Api.http) percorre o fluxo inteiro, do token à consolidação. Rode um exemplo por vez: todos usam as mesmas portas.

## Testes

```bash
dotnet test MyBank.slnx   # sobe os próprios containers; não usa o docker compose
```

Regras do domínio testadas sem banco, contrato da API contra um PostgreSQL real e testes de dependência entre projetos.

A pasta `tests/MyBank.Tests/Contract` é idêntica em todos os exemplos do repositório. É ela que garante que mudou a arquitetura, e não o comportamento. O que cada exemplo precisa informar a esses testes está em `ArchitectureAdapter.cs`.

## Decisão

Prós, contras e quando usar: [ADR-001](docs/decisions/ADR-001-monolito-em-camadas.md).

Decisões técnicas válidas para o domínio, herdadas pelos demais exemplos salvo quando dizem o contrário:

- [ADR-002: PostgreSQL como fonte de verdade, com as garantias no banco](docs/decisions/ADR-002-postgresql-e-garantias-no-banco.md)
- [ADR-003: Lançamento, saldo e evento na mesma transação (Transactional Outbox, sem broker)](docs/decisions/ADR-003-outbox-transacional-sem-broker.md)
- [ADR-004: Trava pessimista por conta para débitos concorrentes](docs/decisions/ADR-004-trava-pessimista-por-conta.md)
- [ADR-005: Idempotência pela chave guardada no próprio lançamento](docs/decisions/ADR-005-idempotencia-no-lancamento.md)
- [ADR-006: Consolidação diária independente da ordem dos eventos](docs/decisions/ADR-006-consolidacao-independente-de-ordem.md)
- [ADR-007: Saldo histórico lido do razão, não do consolidado](docs/decisions/ADR-007-saldo-historico-pelo-razao.md)
- [ADR-008: Domínio isolado, sem interfaces de repositório](docs/decisions/ADR-008-dominio-isolado-sem-repositorio.md)
- [ADR-009: Autenticação JWT/OIDC e autorização por titular da conta](docs/decisions/ADR-009-autenticacao-jwt-autorizacao-por-titular.md)
- [ADR-010: Documentação interativa da API com Scalar e Swagger UI](docs/decisions/ADR-010-documentacao-interativa-da-api.md)
