# ADR-001: Monólito em camadas, com o worker em processo separado

**Status:** Aceito · **Data:** 2026-12-22

## Contexto

Contas, lançamentos e saldo precisam mudar juntos, na mesma transação. A consolidação diária pode atrasar, mas não pode atrapalhar os lançamentos. O time e o volume não justificam operar vários serviços.

## Decisão

- Um repositório, uma versão e um banco. Dois processos: `Api` e `Worker`.
- Projetos com dependência em um sentido: `Api` e `Worker` → `Core` → `Domain`.
- A comunicação entre lançamento e consolidação é pela outbox, no próprio banco.
- `DbContext` usado diretamente, sem interfaces de repositório ([ADR-008](ADR-008-dominio-isolado-sem-repositorio.md)).

## Alternativas consideradas

| Alternativa | Por que não aqui |
| --- | --- |
| Microsserviços | Transformariam uma transação local em um problema distribuído, sem ganho no tamanho atual |
| Monólito modular | Cada área do negócio teria o próprio contrato e as próprias tabelas. Vale quando as áreas crescem ou mudam de mãos |
| Um processo só, com o worker dentro da API | Uma falha ou um pico na consolidação afetaria os lançamentos |
| Um projeto só | Nada impediria uma regra de depender do banco ou do HTTP |

## Prós

- Consistência forte com uma transação comum.
- Simples de rodar, testar, publicar e depurar.
- Pouco código: a referência é o menor exemplo do repositório.
- Consolidação parada ou lenta não derruba lançamentos.

## Contras

- Publica-se tudo junto: uma mudança pequena leva o sistema inteiro.
- Não há fronteira entre as áreas do negócio: lançamentos e consolidação usam as mesmas tabelas. O que o compilador separa são as camadas.
- Escala-se a API inteira, não uma parte dela.
- `LedgerService` só é testado com banco.

## Quando usar

- Quase todo sistema novo: dá tempo de descobrir as fronteiras antes de pagar por elas.
- Um time, ou poucos, trabalhando juntos.
- Operações que precisam de uma transação única.

## Quando não usar

- Partes com exigências muito diferentes de escala, disponibilidade ou tecnologia.
- Muitos times que precisam publicar sem esperar uns pelos outros.
