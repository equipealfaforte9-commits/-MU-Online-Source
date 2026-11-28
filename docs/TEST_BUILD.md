# Primeira build de testes

## Estado desta entrega

Esta branch adiciona o primeiro protótipo executável de rede do projeto. Ainda não é o MMORPG 3D completo e não contém cliente gráfico.

### Incluído
- Servidor HTTP em .NET 10.
- Endpoint de saúde em `/health`.
- Estado do campo inicial em `/api/world`.
- Conexão multiplayer por WebSocket em `/ws`.
- Entrada e saída de jogadores.
- Movimento validado pelo servidor, com limites de mapa e limite de deslocamento por mensagem.
- Chat global de teste, com limite de 180 caracteres.
- Workflow do GitHub Actions para compilar e publicar um artefato.

### Executar localmente

Requer .NET SDK 10:

```bash
dotnet run --project server/MuOnline.Server.csproj
```

O servidor escuta em `http://localhost:8080`.

- Saúde: `http://localhost:8080/health`
- Mundo: `http://localhost:8080/api/world`
- WebSocket: `ws://localhost:8080/ws`

### Protocolo WebSocket

Enviar movimento:

```json
{"type":"move","x":4,"y":2}
```

Enviar mensagem global:

```json
{"type":"chat","text":"Olá, mundo!"}
```

O servidor responde com mensagens JSON dos tipos `joined`, `player_moved`, `chat`, `system` e `error`.

## Limitações conhecidas

- Sessões e jogadores ficam em memória; reiniciar o servidor limpa o mundo.
- Não há contas, autenticação, banco de dados, personagem persistente, combate, monstros, inventário ou cliente 3D nesta entrega.
- O WebSocket ainda é um protocolo de desenvolvimento e não deve ser exposto publicamente como servidor de produção.
- O pacote RAR externo ainda não foi integrado. Só serão aproveitados arquivos cuja origem, licença e compatibilidade sejam verificadas. O projeto exige código e recursos originais ou devidamente licenciados.

## Próximas etapas

1. Executar e validar o build automático.
2. Criar cliente de teste para conectar, mostrar jogadores e enviar movimento/chat.
3. Adicionar autenticação de desenvolvimento e persistência PostgreSQL.
4. Integrar o primeiro cenário e personagens originais no cliente 3D.
