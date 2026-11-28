# Pipeline de entrada de assets MU Online

## Estado
O pacote de referência ainda precisa estar disponível no workspace desta branch. Portanto, nenhum BMD/OZJ/OZT foi importado, convertido ou incluído no APK. Esta pasta prepara e valida a auditoria; não representa integração gráfica concluída.

## Auditoria automática
Depois de extrair um pacote autorizado, execute na raiz do repositório:

```bash
python tools/asset_pipeline/audit_assets.py ./referencia-extraida --out build/asset-audit
```

A ferramenta gera `asset-inventory.json` e `asset-inventory.csv`, contendo:
- Caminho relativo, extensão, categoria e tamanho de cada arquivo.
- Hash SHA-256 por arquivo, para conferir integridade.
- Grupos de arquivos com conteúdo idêntico.
- Lista de arquivos vazios.
- Exclusão de links simbólicos, evitando seguir caminhos para fora da pasta de origem.

Para uma contagem preliminar mais rápida, sem calcular hashes:

```bash
python tools/asset_pipeline/audit_assets.py ./referencia-extraida --out build/asset-audit --no-hash
```

Os testes automatizados rodam pelo GitHub Actions em alterações nessa ferramenta e em pull requests. Também podem ser executados localmente com:

```bash
python -m unittest discover -s tools/asset_pipeline/tests -v
```

## Fluxo obrigatório
1. Receber o arquivo de origem e registrar sua procedência e autorização de uso.
2. Extrair em ambiente isolado, sem sobrescrever arquivos do projeto.
3. Gerar o inventário e conferir duplicados, arquivos vazios e hashes.
4. Separar os formatos legados (BMD, OZJ, OZT) dos formatos já aceitos pelo Godot.
5. Identificar versões/variantes e testar decodificadores em cópias de amostra. Nunca converter o pacote inteiro antes de validar um modelo e uma textura.
6. Converter apenas recursos autorizados para formatos de intercâmbio (preferencialmente glTF/GLB para modelos e PNG para texturas), preservando UVs, materiais, hierarquia, escala e animações quando disponíveis.
7. Importar uma única peça de teste no Godot e validar visualmente no Android.
8. Registrar cada arquivo convertido, ferramenta/versão, origem, licença, atribuição e hash SHA-256.

## Critérios para primeira prova visual
- Um personagem completo, sem meshes geométricos improvisados.
- Uma armadura com textura correta e UVs preservadas.
- Uma arma e um escudo equipados.
- Uma asa, caso o pacote contenha um modelo compatível.
- Materiais sem rosa/magenta, textura ausente ou transparência incorreta.
- Escala, pivô e orientação consistentes com o esqueleto.
- APK e captura real de execução antes de declarar concluído.

## Segurança e licença
Não distribuir nem publicar conteúdo extraído de cliente/servidor comercial sem autorização expressa ou licença compatível. Se a permissão não estiver clara, usar apenas para análise privada e substituir por recursos próprios/licenciados na build distribuída.

## Limitações técnicas conhecidas
BMD, OZJ e OZT não são formatos de importação nativa do Godot. A conversão depende de identificar precisamente a variante do formato e suas dependências (esqueleto, animações, mapas de textura e arquivos auxiliares). Não assumir que renomear a extensão converte o conteúdo.
