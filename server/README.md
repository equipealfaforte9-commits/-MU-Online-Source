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

- Host HTTP mínimo com endpoint de health check.
- Biblioteca de regras de domínio independente da rede.
- Validação inicial de deslocamento para rejeitar posições inválidas e saltos acima do limite configurado.
- Registro temporário de sessões em memória, com uma sessão ativa por conta, atualização de heartbeat e remoção protegida pelo identificador da sessão.
- Testes automatizados para validação de movimento e ciclo de vida das sessões.

## Limitações conhecidas

O registro de sessões existe somente na memória do processo: reiniciar o servidor apaga as sessões. Ainda não há autenticação, banco de dados, protocolo multiplayer, sincronização entre servidores, combate, cliente 3D ou persistência. O health check confirma apenas que o processo está ativo.
