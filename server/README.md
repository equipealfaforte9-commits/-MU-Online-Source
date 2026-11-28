# Servidor dedicado — base inicial

Este diretório contém o núcleo inicial do servidor original.

## Requisitos

- .NET 10 SDK
- PostgreSQL 16 para persistência e testes de integração

## Executar

Na raiz do repositório:

```bash
dotnet run --project server/src/MuOnline.Server/MuOnline.Server.csproj
```

A API `/health` confirma somente que o processo iniciou. Ela não representa autenticação, multiplayer ou gameplay completos.

## Banco de dados

A migração inicial está em `server/database/migrations/001_create_game_characters.sql`.

Aplicação manual:

```bash
psql "$MU_DATABASE" -f server/database/migrations/001_create_game_characters.sql
```

A conexão deve ser configurada por variável de ambiente/secret, nunca gravada no repositório. A camada de persistência recebe o identificador da conta do servidor autenticado; o cliente não escolhe a conta proprietária do personagem.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

Os testes de integração PostgreSQL exigem a variável `MU_TEST_DATABASE` e o schema aplicado. O GitHub Actions prepara um PostgreSQL descartável automaticamente.

## Estado atual

- Servidor HTTP mínimo e health check.
- Regras de domínio isoladas da rede.
- Validação inicial de movimento no servidor.
- Registro de sessões em memória, com controle de duplicidade e heartbeat.
- Modelo de personagens para Cavaleiro Negro, Mago Negro e Fada Elfa.
- Repositório PostgreSQL para criar, consultar e listar personagens.
- Restrições no banco para nomes, classes, níveis e experiência.

## Limitações

O armazenamento de personagens está implementado no núcleo, mas ainda não há serviço de autenticação/contas, API de seleção de personagem, atualização de progresso, protocolo multiplayer, sincronização de sessões entre processos, combate ou cliente 3D. A conta proprietária precisa vir de autenticação confiável antes de expor essas operações por rede.
