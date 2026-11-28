# Servidor dedicado — base inicial

Este diretório contém o primeiro núcleo executável do servidor original.

## Requisitos

- .NET 10 SDK

## Executar

Na raiz do repositório:

```bash
dotnet run --project server/src/MuOnline.Server/MuOnline.Server.csproj
```

A API de diagnóstico fica disponível em `/health`. Ela confirma somente que o processo iniciou; não representa autenticação, multiplayer ou gameplay implementados.

## Testes

```bash
dotnet test server/tests/MuOnline.GameCore.Tests/MuOnline.GameCore.Tests.csproj
```

## Estado atual

- Host HTTP mínimo para health check.
- Biblioteca de regras de domínio independente da rede.
- Validação inicial de deslocamento para impedir posições inválidas e saltos acima do limite configurado.
- Testes automatizados para os casos aceitos e rejeitados.

Ainda não existem login, banco de dados, protocolo multiplayer, sessões, combate, cliente 3D ou persistência. Essas partes serão adicionadas em etapas e não devem ser tratadas como prontas.
