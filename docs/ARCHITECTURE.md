# Arquitetura técnica inicial

Status: proposta para prototipagem; decisões de engine e linguagem ainda não estão congeladas.

## Princípios
- Servidor autoritativo: o cliente envia intenções; o servidor valida e calcula resultados.
- Separação entre apresentação, regras de jogo, persistência e transporte de rede.
- Contratos compartilhados e protocolo versionado.
- Segurança por padrão: validação de entrada, limites de frequência, autenticação segura e segredos fora do repositório.
- Sistemas pequenos, testáveis e documentados.

## Componentes
### Cliente 3D (`client/`)
Responsável por renderização, câmera, controles, interface, áudio e apresentação de animações. Não decide recompensas, dano final, drops ou propriedade de itens.

### Servidor dedicado (`server/`)
Responsável por sessões, estado do mundo, movimento validado, combate, IA de monstros, experiência, drops e regras multiplayer. É a fonte de verdade mesmo se o cliente for modificado.

### Serviços (`services/`)
Autenticação, criação de conta, gateway de conexão e operações administrativas. Manter interfaces claras sem antecipar microserviços desnecessários.

### Persistência
PostgreSQL é o candidato inicial. Migrações versionadas; nunca alterar banco sem migração reproduzível.

### Contratos (`shared/`)
Mensagens, enums, DTOs e versões de protocolo. Não compartilhar lógica de confiança entre cliente e servidor.

## Fluxo de combate
1. Cliente envia intenção de ataque, identificador da ação e alvo.
2. Servidor verifica sessão, distância, estado, cooldown e regras.
3. Servidor calcula acerto e dano usando estado autoritativo.
4. Servidor persiste o necessário e publica o resultado.
5. Cliente apresenta animação e efeitos a partir do resultado recebido.

## Segurança
- Senhas armazenadas somente como hashes fortes com salt via biblioteca consolidada.
- IDs estáveis para contas, personagens e itens.
- Transações para operações que alterem inventário, moeda ou comércio.
- Validar tamanho, tipo, frequência e conteúdo de toda mensagem.
- Rate limiting para login e ações sensíveis.
- Não aceitar do cliente valores finais de HP, XP, moeda, dano ou drops.
- Logs sem senhas, tokens ou dados sensíveis.

## Engine e linguagem
Godot 4 é a primeira candidata para um protótipo 3D; servidor .NET/C# e PostgreSQL são candidatos. Antes de fixar a stack, comparar exportação para Android/desktop, rede, pipeline de animação e modelos, desempenho em dispositivos-alvo, ferramentas de depuração e custos/licenças.

## Estrutura planejada
```
client/
server/
services/
shared/
database/
assets/
tools/
tests/
docs/
  adr/
.github/workflows/
```

## Critérios de conclusão
- Código integrado ao fluxo real.
- Testes automatizados relevantes.
- Tratamento de falhas e logs.
- Instruções de execução reproduzíveis.
- Nenhuma credencial versionada.
- Critérios de aceite demonstrados.
