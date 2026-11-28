# Primeira build de testes

## Estado desta entrega

Esta branch contém o primeiro protótipo de rede e o primeiro cliente 3D provisório. Ainda não é o MMORPG completo nem uma APK pronta para instalação.

### Servidor incluído
- Servidor HTTP em .NET 10.
- Endpoint de saúde em `/health`.
- Estado do campo inicial em `/api/world`.
- Conexão multiplayer por WebSocket em `/ws`.
- Entrada e saída de jogadores.
- Movimento validado pelo servidor, com limites de mapa e deslocamento por mensagem.
- Chat global de teste, com limite de 180 caracteres.
- GitHub Actions para compilar e publicar o servidor como artefato.

### Cliente 3D incluído
- Projeto Godot 4.3 com cena 3D, terreno provisório, iluminação e câmera.
- Personagens representados por cápsulas 3D provisórias.
- Campo para endereço WebSocket do servidor.
- Controles direcionais por toque/clique.
- Envio de movimento e recepção da posição autoritativa do servidor.
- Chat global conectado ao servidor.
- GitHub Actions que abre/importa o projeto em modo headless e valida a análise dos recursos e scripts.

## Executar o servidor localmente

Requer .NET SDK 10:

```bash
dotnet run --project server/MuOnline.Server.csproj
```

O servidor escuta em `http://localhost:8080`.

- Saúde: `http://localhost:8080/health`
- Mundo: `http://localhost:8080/api/world`
- WebSocket: `ws://localhost:8080/ws`

## Abrir o cliente 3D

Requer Godot 4.3 ou superior:

1. Abra/importa a pasta `client/godot` no Godot.
2. Execute o projeto.
3. Inicie o servidor conforme as instruções acima.
4. Informe no cliente o endereço WebSocket acessível pelo dispositivo.
5. Se servidor e celular estiverem na mesma rede, use o IP local do computador/servidor, por exemplo `ws://192.168.0.10:8080/ws`.
6. Toque em Conectar e teste os controles e o chat.

O endereço `127.0.0.1` só funciona quando o servidor está no mesmo dispositivo em que o cliente é executado.

## Teste automatizado de multiplayer

O workflow também inicia o servidor e executa `tools/tests/test_multiplayer.py` com dois clientes WebSocket. O teste confirma snapshot do mundo ao entrar, visibilidade de novos jogadores, movimento sincronizado, chat global e remoção ao desconectar.

## Protocolo WebSocket

Enviar movimento:

```json
{"type":"move","x":4,"y":2}
```

Enviar mensagem global:

```json
{"type":"chat","text":"Olá, mundo!"}
```

O servidor responde com mensagens JSON dos tipos `joined`, `player_moved`, `chat`, `system` e `error`.

## Validação automatizada já realizada

- Build e publicação do servidor .NET 10: aprovados no GitHub Actions.
- Importação e análise headless do projeto Godot 4.3: aprovadas no GitHub Actions.
- Artefato `mu-online-test-server`: gerado pelo pipeline do servidor.

Essas verificações confirmam compilação/importação. Ainda falta executar um teste funcional com dois clientes conectados ao mesmo servidor e validar a experiência no aparelho.

## Limitações conhecidas

- Ainda não existe APK Android exportada.
- Personagens são marcadores 3D provisórios, sem modelos, esqueleto ou animações finais.
- Sessões e jogadores ficam em memória; reiniciar o servidor limpa o mundo.
- Não há contas, autenticação, personagem persistente, combate, monstros, inventário ou mapas finais.
- O WebSocket é um protocolo de desenvolvimento e não deve ser exposto publicamente como servidor de produção.
- O pacote RAR externo foi catalogado, mas nenhum arquivo proprietário foi copiado para o repositório. A origem, licença e compatibilidade precisam ser verificadas antes de qualquer integração.

## Próximas etapas

1. Fazer teste funcional automatizado de dois clientes, movimento e chat.
2. Preparar execução remota do servidor para testes entre dispositivos.
3. Exportar uma APK Android de desenvolvimento.
4. Validar conexão e controles no celular.
5. Depois, avançar para personagens, animações, monstros, combate, inventário e cenário original.
