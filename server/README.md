# Servidor dedicado — base inicial

Este diretório contém o núcleo inicial do servidor original.

## Requisitos

- .NET 10 SDK
- PostgreSQL 16
- Variável `MU_DATABASE` ou `ConnectionStrings__GameDatabase` com a connection string PostgreSQL

## Executar

```bash
dotnet run --project server/src/MuOnline.Server/MuOnline.Server.csproj
```

A API `/health` confirma somente que o processo iniciou. Não representa multiplayer ou gameplay completos.

## Migrações

Aplique as migrações em ordem:

```bash
psql "$MU_DATABASE" -f server/database/migrations/001_create_game_characters.sql
psql "$MU_DATABASE" -f server/database/migrations/002_create_game_accounts.sql
psql "$MU_DATABASE" -f server/database/migrations/003_create_game_sessions.sql
```

## API de autenticação (fase inicial)

- `POST /api/auth/register` — cria conta e emite sessão.
- `POST /api/auth/login` — verifica credenciais e emite sessão.
- `GET /api/auth/me` — retorna a conta vinculada ao bearer token validado.
- `POST /api/auth/logout` — revoga a sessão atual.

O token é retornado somente na emissão. O banco armazena somente seu digest SHA-256. Login e cadastro têm limites por endereço IP (5 tentativas/minuto e 3 cadastros/hora, respectivamente). Falhas de login não distinguem usuário inexistente de senha incorreta; falhas de cadastro usam mensagem genérica.

Envie o token no cabeçalho `Authorization: Bearer <token>`. Não armazene segredos no repositório. Configure HTTPS no proxy/host de implantação antes de expor a API publicamente; esta etapa ainda não representa autorização para lançamento público.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

Os testes de integração exigem `MU_TEST_DATABASE` e as três migrações aplicadas. O GitHub Actions prepara um PostgreSQL descartável automaticamente.

## Estado e limitações

- Servidor HTTP e health check.
- Cadastro, login, consulta da conta da sessão e logout conectados ao PostgreSQL.
- Hash de senha via PasswordHasher do ASP.NET Core.
- Sessões persistidas com tokens aleatórios de 256 bits, digest SHA-256, expiração padrão de 12 horas e revogação.
- Rate limiting básico por IP na borda HTTP.
- Personagens persistidos em PostgreSQL, com classes iniciais Dark Knight, Dark Wizard e Fairy Elf.
- Validação inicial de movimento no servidor.

Ainda faltam testes HTTP automatizados de ponta a ponta, configuração de HTTPS no ambiente de hospedagem, observabilidade/alertas de abuso, recuperação de senha, seleção de personagem por API, protocolo multiplayer, combate e cliente 3D. A API não deve ser considerada pronta para produção até concluir essas etapas e revisar a configuração de proxy/IP confiável.
