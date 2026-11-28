# Cliente 3D — protótipo inicial

Este projeto Godot 4 é o primeiro cliente 3D de validação do protocolo multiplayer do servidor.

## O que existe nesta etapa

- Cena 3D original de teste com terreno, iluminação e câmera.
- Personagens provisórios construídos com geometria básica do próprio Godot.
- Campo para informar o endereço WebSocket.
- Controles direcionais por toque/clique.
- Sincronização de posição com o servidor.
- Chat global conectado ao WebSocket existente.
- Renderizador Compatibility para facilitar testes em dispositivos móveis.

## Executar

1. Instale/abra Godot 4.3 ou superior.
2. Importe a pasta client/godot.
3. Execute o projeto.
4. Inicie o servidor .NET conforme docs/TEST_BUILD.md.
5. Informe no cliente o endereço WebSocket acessível pelo dispositivo, por exemplo ws://192.168.0.10:8080/ws quando servidor e celular estiverem na mesma rede.
6. Toque em Conectar e teste movimentação e chat.

ws://127.0.0.1:8080/ws funciona somente quando o servidor está no mesmo dispositivo. Para teste entre aparelhos, use o IP da máquina/servidor e permita a porta 8080 no firewall.

## Limitações

- Esta ainda não é uma build Android/APK.
- Personagens são marcadores 3D provisórios, sem modelos, esqueleto ou animações finais.
- O servidor mantém sessões apenas em memória.
- Não há login, criação persistente de personagem, combate, monstros, inventário ou mapas finais.
- O cliente é um protótipo de integração e precisa passar por validação no Godot antes de ser considerado pronto para teste.

## Recursos gráficos

Nenhum modelo, textura, mapa ou áudio extraído de jogos comerciais foi copiado para esta pasta. Os recursos do arquivo de referência permanecem em auditoria de origem, licença e compatibilidade.
