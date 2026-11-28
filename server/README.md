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
```

Conexões e credenciais devem ser configuradas por variáveis de ambiente/segredos, nunca gravadas no repositório.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

Os testes de integração exigem `MU_TEST_DATABASE` e as duas migrações aplicadas. O GitHub Actions prepara um PostgreSQL descartável automaticamente.

## Estado atual

- Servidor HTTP mínimo e health check.
- Regras de domínio isoladas da rede.
- Validação inicial de movimento no servidor.
- Registro temporário de sessões em memória.
- Tokens opacos de sessão com 256 bits aleatórios, digest SHA-256, expiração e revogação.
- Personagens persistidos em PostgreSQL, com classes iniciais Dark Knight, Dark Wizard e Fairy Elf.
- Cadastro de contas com nomes de usuário e hash de senha usando o PasswordHasher do ASP.NET Core.
- Verificação de senha e prevenção de nomes de usuário duplicados sem diferenciar maiúsculas/minúsculas.

## Limitações de segurança e produto

O registro de tokens é local ao processo: tokens deixam de valer quando o servidor reinicia e não são compartilhados entre instâncias. A API pública ainda não emite tokens nem expõe login. Antes de liberar login pela rede, será necessário integrar o serviço ao fluxo de autenticação, persistir sessões, adicionar limitação de tentativas e respostas que não revelem se uma conta existe. Também faltam seleção de personagem por API, protocolo multiplayer, combate e cliente 3D.
