# Contribuindo

## Antes de começar
Leia `README.md`, `docs/ARCHITECTURE.md` e `docs/ROADMAP.md`. O projeto é independente e deve usar código e recursos originais ou devidamente licenciados.

## Regras
- Não adicionar executáveis, código-fonte ou assets extraídos de jogos comerciais.
- Não adicionar senhas, tokens, chaves privadas, dumps de banco ou dados pessoais.
- Manter alterações pequenas e focadas.
- Documentar decisões técnicas relevantes em `docs/adr/`.
- Adicionar testes para regras de gameplay, rede, autenticação e persistência.
- Não declarar sistemas concluídos sem integração e evidência de teste.

## Commits
Use mensagens claras, por exemplo:
- `feat(server): add session handshake`
- `fix(combat): validate attack range`
- `test(protocol): cover invalid message sizes`
- `docs: record engine evaluation`

## Pull requests
Descreva objetivo, escopo, como testar, riscos e limitações. Informe explicitamente o que ainda não foi implementado.

## Assets
Todo asset deve ter origem, autor, licença, URL de origem quando aplicável e restrições de uso registradas em `assets/ASSET_LICENSES.md`.
