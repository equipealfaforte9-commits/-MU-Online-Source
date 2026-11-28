# MU Online Source — Original MMORPG Project

Projeto de MMORPG 3D multiplayer inspirado na experiência clássica de MU Online, desenvolvido com código e recursos originais. Este repositório é independente do projeto Alpha Forte e de Monster Legacy.

## Objetivo

Construir uma base real, modular, testável e expansível para:
- cliente 3D;
- servidor dedicado e autoritativo;
- autenticação e persistência;
- personagens, classes, atributos e progressão;
- mapas, monstros, combate e habilidades;
- inventário, equipamentos, itens e drops;
- party, guild, chat, comércio e PvP;
- ferramentas de desenvolvimento, testes e CI.

## Diretrizes obrigatórias

1. Não copiar código-fonte, marcas visuais, modelos, texturas, sons, mapas ou outros arquivos proprietários de MU Online ou de terceiros.
2. Criar ou utilizar somente código e assets originais, licenciados de forma compatível ou em domínio público.
3. O servidor é a autoridade para validar movimento, combate, inventário, recompensas e transações.
4. Nunca confiar no cliente para conceder itens, Zen, experiência ou resultados de combate.
5. Não colocar senhas, tokens, chaves privadas ou credenciais no Git.
6. Cada sistema deve incluir testes, documentação mínima e critérios verificáveis de conclusão.
7. Não declarar um recurso concluído se existir apenas uma interface ilustrativa ou código sem integração.

## Linha técnica inicial (proposta a validar)

- Cliente 3D: Godot 4, com GDScript ou C# conforme compatibilidade e desempenho demonstrados.
- Servidor: .NET/C# com serviços modulares e simulação autoritativa.
- Banco de dados: PostgreSQL.
- Protocolos: definir e documentar um protocolo próprio, versionado e validado.
- CI: GitHub Actions para build, lint e testes automatizados.

Antes de consolidar estas escolhas, registrar uma avaliação técnica curta, incluindo suporte multiplataforma, ferramentas disponíveis, custos de operação e riscos.

## Escopo inicial jogável (vertical slice)

1. Login e criação de conta em ambiente de desenvolvimento.
2. Criação e seleção de personagem.
3. Uma área inicial original inspirada na função de Lorencia, sem copiar seu mapa ou assets.
4. Três arquétipos iniciais: guerreiro, mago e arqueira.
5. Movimento 3D, câmera, animações básicas e sincronização multiplayer.
6. Um monstro original, combate básico, HP/XP e respawn.
7. Inventário simples e equipamento de arma/armadura.
8. Persistência de personagem e progresso no banco.

## Estrutura planejada

```text
/
├── client/                 # Cliente 3D
├── server/                 # Servidor dedicado e simulação
├── services/               # Auth, gateway e serviços auxiliares
├── shared/                 # Contratos, protocolo e modelos compartilhados
├── assets/                 # Assets originais/licenciados e metadados
├── tools/                  # Scripts de desenvolvimento e pipeline de assets
├── tests/                  # Testes unitários, integração e carga
├── docs/                   # Arquitetura, decisões e guias
└── .github/workflows/      # CI
```

## Fases

- Fase 0 — validar ferramentas, arquitetura, licenças e pipeline.
- Fase 1 — protocolo, servidor, banco, autenticação e testes.
- Fase 2 — cliente 3D, câmera, movimento e sincronização.
- Fase 3 — personagem, animações, monstros e combate.
- Fase 4 — mapas, itens, inventário, equipamentos e progressão.
- Fase 5 — party, guild, chat, comércio, PvP e eventos.
- Fase 6 — segurança, otimização, documentação e builds de teste.

## ECC Tools e agentes de IA

Inspecionar primeiro as capacidades efetivamente disponíveis no ambiente ECC Tools. Usar apenas comandos, integrações e agentes documentados e acessíveis. Não presumir que o ECC Tools fornece automaticamente modelagem 3D, geração de animação ou execução de builds; verificar cada ferramenta e registrar como ela será usada.

## Status

Repositório inicializado com este documento de visão e diretrizes. Nenhum cliente, servidor ou sistema de jogo é considerado implementado ainda.
