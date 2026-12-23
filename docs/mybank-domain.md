# MyBank: o domínio de todos os exemplos

Um banco pequeno, com uma parte difícil: dinheiro não pode sumir, surgir nem ser contado duas vezes. É simples de entender e difícil o bastante para que a arquitetura faça diferença.

## O que o sistema faz

- **Abre contas** com titular e saldo inicial.
- **Registra lançamentos** de crédito e débito em um razão imutável.
- **Informa o saldo** atual ou em qualquer instante do passado.
- **Consolida cada dia**: abertura, créditos, débitos e fechamento.

## Regras

| Regra | Como é garantida |
|---|---|
| O saldo nunca fica negativo | A conta é travada durante o lançamento. Um `CHECK` no banco é a última barreira |
| Lançamento confirmado não muda | Trigger que recusa `UPDATE` e `DELETE`. Correção é um novo lançamento |
| Repetir um pedido não lança duas vezes | `Idempotency-Key` obrigatória, única por conta |
| Mesma chave com outro conteúdo é recusada | `409 idempotency_key_reused` |
| Só o titular vê e movimenta a conta | A claim `sub` do token é comparada com o titular |
| Consolidação parada não impede lançamentos | Outbox gravada junto e processada depois |
| O saldo histórico é exato mesmo com a consolidação atrasada | Vem do razão, não do resumo |
| Só BRL, até duas casas decimais | Validação no domínio e `numeric(19,2)` no banco |

## API

| Método e rota | O que faz |
|---|---|
| `POST /api/v1/accounts` | Abre conta (exige o papel `accounts-admin`) |
| `POST /api/v1/accounts/{id}/entries` | Registra lançamento (exige `Idempotency-Key`) |
| `GET /api/v1/accounts/{id}/entries/{entryId}` | Consulta um lançamento |
| `GET /api/v1/accounts/{id}/balance?at=` | Saldo atual ou no instante informado, com fuso |
| `GET /api/v1/accounts/{id}/daily-balances?from=&to=` | Consolidação por dia e quanto falta consolidar |
| `GET /health/live` · `/health/ready` · `/health/projection` | Saúde do processo, do banco e da consolidação |
| `POST /dev/token` | Token de teste, só em Development |

Erros seguem o Problem Details, com um `code` estável (ex.: `insufficient_funds`).

## O contrato comum

Cada exemplo traz os **mesmos testes de contrato**, em `tests/MyBank.Tests/Contract`. Eles tratam o sistema como caixa-preta: falam HTTP e conferem o banco. É o que garante que muda a arquitetura, e não o comportamento.
