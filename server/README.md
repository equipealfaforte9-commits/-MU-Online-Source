# Servidor dedicado — base inicial

Este diretório contém o núcleo inicial do servidor original.

## Requisitos

- .NET 10 SDK
- PostgreSQL 16 para persistência e testes de integração

## Executar

```bash
dotnet run --project server/src/MuOnline.Server/MuOnline.Server.csproj
```

A API `/health` confirma somente que o processo iniciou. Não representa autenticação, multiplayer ou gameplay completos.

## Banco de dados

Aplique as migrações em ordem:

```bash
psql "$MU_DATABASE" -f server/database/migrations/001_create_game_characters.sql
psql "$MU_DATABASE" -f server/database/migrations/002_create_game_accounts.sql
psql "$MU_DATABASE" -f server/database/migrations/003_create_game_sessions.sql
```

Conexões e credenciais devem ser configuradas por variáveis de ambiente/segredos, nunca gravadas no repositório.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

Os testes de integração exigem `MU_TEST_DATABASE` e as três migrações aplicadas. O GitHub Actions prepara um PostgreSQL descartável automaticamente.

## Estado atual

- Servidor HTTP mínimo e health check.
- Regras de domínio isoladas da rede.
- Validação inicial de movimento no servidor.
- Registro temporário de presença de jogadores em memória.
- Tokens opacos de sessão com 256 bits aleatórios, digest SHA-256, expiração e revogação.
- Serviço adicional de sessões persistidas no PostgreSQL: digest do token, conta, validade e revogação.
- Personagens persistidos em PostgreSQL, com classes iniciais Dark Knight, Dark Wizard e Fairy Elf.
- Cadastro de contas com nomes de usuário e hash de senha usando o PasswordHasher do ASP.NET Core.
- Verificação de senha e prevenção de nomes de usuário duplicados sem diferenciar maiúsculas/minúsculas.

## Limitações de segurança e produto

O serviço PostgreSQL de sessões é uma fundação de domínio e ainda não está conectado aos endpoints HTTP. A API pública ainda não expõe login, logout ou validação de sessão. Antes de liberar autenticação pela rede, será necessário integrar os serviços, aplicar rate limiting, respostas genéricas contra enumeração de contas, configuração segura de HTTPS e testes HTTP de ponta a ponta. Também faltam seleção de personagem por API, protocolo multiplayer, combate e cliente 3D.
