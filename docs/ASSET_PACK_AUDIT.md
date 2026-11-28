# Auditoria do pacote 99zFREE-AM-VS2026

Data da inspeção: 2026-11-28  
Arquivo analisado: `99zFREE-AM-VS2026.rar` (RAR v5, aproximadamente 250 MiB)

## Resultado da leitura do arquivo

O arquivo foi aberto e sua listagem interna foi percorrida. Foram encontrados aproximadamente 9.301 registros (arquivos e diretórios). A pasta `Cliente/Data` contém os seguintes tipos de recursos:

| Extensão | Quantidade | Uso provável |
|---|---:|---|
| `.OZJ` | 2.903 | Texturas/imagens; amostras são JPEG com extensão MU |
| `.OZT` | 775 | Texturas em formato TGA/variante MU; conversão precisa ser validada |
| `.BMD` | 2.400 | Modelos 3D do cliente MU; formato proprietário |
| `.WAV` | 556 | Áudio |
| `.MAP` | 24 | Dados de mapas |
| `.ATT` | 41 | Dados de colisão/terreno |
| `.OBJ` | 24 | Modelos/objetos auxiliares |
| `.OZB` | 19 | Recursos binários auxiliares |
| `.TGA` | 10 | Texturas |
| `.BMP` | 6 | Imagens |

## Pastas visuais mais relevantes

- `Cliente/Data/Item`: 1.226 registros — texturas e modelos associados a itens.
- `Cliente/Data/Player`: 1.201 registros — modelos e recursos de personagens/equipamentos.
- `Cliente/Data/Monster`: 379 registros — monstros e recursos associados.
- `Cliente/Data/Interface`: 300 registros — interface e imagens.
- `Cliente/Data/Skill`: 225 registros — recursos de habilidades.
- `Cliente/Data/NPC`: 139 registros — NPCs.
- `Cliente/Data/Effect`: 88 registros — efeitos.
- Pastas `World*` e `Object*`: cenários, terrenos e objetos de mapa.

## Conteúdo de servidor encontrado

O pacote também contém diretórios de ConnectServer, DataServer, JoinServer, GameServer e Castle Siege, arquivos de configuração, scripts Lua, dados de terreno, SQL e ferramentas auxiliares.

Esses executáveis e configurações pertencem ao pacote de origem. Não devem ser copiados nem executados como se fossem parte do nosso servidor .NET. Scripts e estruturas SQL só poderão ser adaptados após revisão de dependências, segurança e compatibilidade.

## Decisão de integração

1. Usar o inventário como referência para planejar o pipeline de importação de recursos.
2. Testar conversão de texturas `.OZJ/.OZT` para formatos aceitos pelo cliente escolhido.
3. Avaliar leitura/importação dos modelos `.BMD`, animações, esqueleto e materiais antes de prometer compatibilidade.
4. Mapear os arquivos `.MAP/.ATT` e conferir coordenadas, colisões e escala.
5. Integrar primeiro um conjunto pequeno de recursos demonstrativos, com testes visuais e de desempenho.

## Bloqueio de licença

O pacote contém arquivos chamados `License.wzt` e créditos da ferramenta MuMaker, mas a inspeção atual não confirmou uma licença clara que autorize redistribuição ou uso comercial de todos os recursos do cliente. Portanto, nenhum recurso original do pacote foi copiado para este repositório. Antes de publicar ou distribuir builds com esses arquivos, é necessário confirmar a titularidade e as permissões aplicáveis.

## Limites desta auditoria

As quantidades acima são contagens do conteúdo do arquivo, não uma confirmação de que cada modelo/textura abre corretamente ou pode ser usado no nosso motor. A compatibilidade técnica depende de conversores/leitores específicos e de validação visual. O inventário não representa integração concluída.
