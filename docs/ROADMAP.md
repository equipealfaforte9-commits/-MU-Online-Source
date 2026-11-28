# Roadmap de desenvolvimento

O projeto avança por entregas verificáveis. Não marcar tarefas como concluídas apenas por existir uma tela ou arquivo.

## Fase 0 — Fundação
- [x] Criar repositório e documento de visão.
- [x] Definir princípios de originalidade, segurança e autoridade do servidor.
- [ ] Verificar ferramentas realmente disponíveis no ECC Tools.
- [ ] Escolher engine após protótipo técnico.
- [ ] Definir pipeline de assets e convenções de contribuição.

Aceite: decisões registradas, ambiente de build reproduzível e licenças rastreáveis.

## Fase 1 — Núcleo servidor
- [ ] Esqueleto executável do servidor dedicado.
- [ ] Configuração por variáveis de ambiente.
- [ ] Protocolo inicial versionado.
- [ ] Persistência e migrações.
- [ ] Cadastro/login de desenvolvimento com hash de senha.
- [ ] Testes de autenticação, validação e reconexão.

Aceite: dois clientes de teste conectam, autenticam e recebem estado básico sem confiar em dados de gameplay enviados pelo cliente.

## Fase 2 — Primeiro cliente 3D
- [ ] Projeto mínimo da engine selecionada.
- [ ] Cena de teste e câmera.
- [ ] Controle de movimento.
- [ ] Conexão com servidor.
- [ ] Sincronização de posição validada pelo servidor.

Aceite: dois clientes veem o movimento um do outro em uma cena de teste.

## Fase 3 — Vertical slice jogável
- [ ] Uma área inicial original.
- [ ] Um personagem jogável e animações essenciais.
- [ ] Um monstro original com IA simples.
- [ ] Combate básico, HP, morte e respawn.
- [ ] XP e persistência.

Aceite: ciclo completo de entrar, explorar, combater, progredir, sair e retornar com estado persistido.

## Fase 4 — Sistemas centrais
- [ ] Inventário e itens com IDs únicos.
- [ ] Equipamentos e atributos.
- [ ] Drops calculados pelo servidor.
- [ ] Habilidades e cooldowns.
- [ ] Mais classes, monstros e áreas.

## Fase 5 — Multiplayer social
- [ ] Party e chat.
- [ ] Guildas.
- [ ] Comércio seguro com transações.
- [ ] PvP com regras configuráveis.
- [ ] Eventos e administração.

## Fase 6 — Alpha e operação
- [ ] Testes de carga e segurança.
- [ ] Monitoramento, métricas e logs.
- [ ] Backup e restauração.
- [ ] Otimização e compatibilidade.
- [ ] Builds de teste e documentação de instalação.

## Regra de progresso
Cada item deve apontar para código, teste, evidência ou decisão documentada. Registrar bloqueios em vez de simular conclusão.
