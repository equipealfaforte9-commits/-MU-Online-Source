# Servidor dedicado — base inicial

Este diretório contém o núcleo inicial do servidor original.

## Requisitos

- .NET 10 SDK
- PostgreSQL 16

## Configuração e execução

Configure `MU_DATABASE` com a connection string PostgreSQL (ou `ConnectionStrings:MuDatabase` via configuração ASP.NET Core). Nunca grave credenciais no repositório.

Aplique as migrações em ordem:

```bash
psql "$MU_DATABASE" -f server/database/migrations/001_create_game_characters.sql
psql "$MU_DATABASE" -f server/database/migrations/002_create_game_accounts.sql
psql "$MU_DATABASE" -f server/database/migrations/003_create_game_sessions.sql
dotnet run --project server/src/MuOnline.Server/MuOnline.Server.csproj
```

`/health` verifica apenas se o processo HTTP está respondendo.

## API de autenticação (fundação inicial)

- `POST /api/auth/register`: recebe `username` e `password`, cria conta e emite token.
- `POST /api/auth/login`: verifica as credenciais e emite token opaco.
- `GET /api/auth/me`: exige `Authorization: Bearer <token>` e retorna o ID da conta validada.
- `POST /api/auth/logout`: revoga o token apresentado no cabeçalho Bearer.

O login usa resposta genérica para credenciais inválidas. As rotas de cadastro e login compartilham um limite inicial de 10 requisições por minuto por endereço IP. Respostas de autenticação recebem `Cache-Control: no-store`. Tokens têm 256 bits aleatórios; somente o digest SHA-256 é persistido no PostgreSQL; validade padrão de 12 horas.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

Os testes de integração exigem `MU_TEST_DATABASE` e as três migrações aplicadas. O GitHub Actions prepara um PostgreSQL descartável automaticamente.

## Estado e limitações

- Servidor HTTP e health check.
- Cadastro e autenticação básica por usuário/senha.
- Sessões persistidas, expiráveis e revogáveis.
- Validação inicial de movimento no servidor.
- Personagens persistidos em PostgreSQL, com classes iniciais Dark Knight, Dark Wizard e Fairy Elf.
- Presença temporária de jogadores ainda em memória.

Esta API é uma primeira fundação, não está pronta para exposição pública/produção. Antes de publicar, configurar HTTPS no host/reverse proxy, validar limites de payload, reforçar proteção contra abuso (incluindo controles distribuídos e bloqueio progressivo), adicionar testes HTTP ponta a ponta e monitoramento. A limitação atual é por IP e por processo. Ainda faltam seleção de personagem por API, protocolo multiplayer, combate e cliente 3D.
