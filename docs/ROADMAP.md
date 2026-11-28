# Roadmap de desenvolvimento

O projeto avança por entregas pequenas. Cada fase precisa de critérios de aceite e testes; não marcar etapas como concluídas apenas por haver documentação ou telas estáticas.

## Fase 0 — Fundação (atual)
- [x] Criar repositório e documentação inicial.
- [ ] Verificar ferramentas reais disponíveis no ECC Tools e registrar instruções compatíveis.
- [ ] Definir plataformas-alvo e decisão técnica da engine.
- [ ] Criar ADRs para engine, servidor e protocolo.

**Aceite:** decisões justificadas, ambiente reproduzível e pipeline inicial de CI.

## Fase 1 — Protótipo técnico
- Cliente com cena 3D, câmera e controle de personagem temporário.
- Servidor dedicado com conexão, sessão e mensagens versionadas.
- Primeiro teste de ida e volta cliente-servidor.
- Build automatizado e testes básicos.

**Aceite:** dois clientes conectam, veem posições sincronizadas e desconectam sem corromper estado.

## Fase 2 — Vertical slice jogável
- Uma área inicial original inspirada em cidade medieval.
- Uma classe inicial e personagem placeholder substituível.
- Movimento, ataque básico, um monstro, HP, morte, respawn e XP.
- Persistência de personagem.

**Aceite:** ciclo jogar/salvar/sair/entrar funciona em servidor dedicado.

## Fase 3 — Sistemas centrais
- Classes e atributos; habilidades.
- Inventário, equipamentos, slots, drops e moeda.
- NPCs, lojas e quests básicas.
- Validação autoritativa e testes de economia.

## Fase 4 — Mundo e conteúdo
- Novos mapas, monstros, chefes e rotas.
- Modelos, rigs, animações, efeitos, áudio e UI originais.
- Pipeline de importação e otimização de assets.

## Fase 5 — Multiplayer social
- Chat, party, guildas, trade seguro e PvP.
- Instâncias/eventos e rankings.
- Ferramentas administrativas e logs.

## Fase 6 — Alpha, segurança e otimização
- Testes de carga, latência, reconexão e falhas.
- Auditoria de segurança e economia.
- Backup/restore e migrações.
- Builds para as plataformas definidas.

## Escopo inicial recomendado
Começar pequeno: uma zona, um personagem jogável, um monstro e um servidor dedicado. Expandir apenas depois que o ciclo básico estiver estável.
