# ADR 0001 — Seleção da engine do cliente 3D

- Status: proposta aberta
- Data: 2026-11-28

## Contexto
O cliente precisa oferecer mundo 3D, câmera, controles, animações, interface, áudio, importação de modelos e exportação para as plataformas que forem confirmadas para o projeto. A escolha deve ser baseada em protótipo executável no ambiente real de desenvolvimento.

## Candidata inicial
Godot 4 será avaliada primeiro por ser uma opção acessível e de código aberto. Isso não constitui decisão definitiva.

## Alternativas
- Godot 4: avaliar pipeline 3D, rede, exportação e integração C# quando necessária.
- Unity: avaliar disponibilidade de ferramentas, pipeline de assets, exportação e condições atuais de licença.
- Unreal Engine: avaliar qualidade visual, requisitos de hardware, tamanho do cliente e complexidade operacional.

## Critérios de decisão
1. Build reproduzível no ambiente disponível.
2. Importação de modelo rigado e animação.
3. Cena 3D com câmera e movimento estáveis.
4. Comunicação com servidor dedicado externo.
5. Exportação para plataformas-alvo.
6. Desempenho em hardware modesto.
7. Ferramentas de depuração e manutenção.
8. Custo e termos de licença aplicáveis.

## Experimento necessário
Criar cena pequena com personagem temporário original, câmera, movimento, uma animação importada e conexão de rede de teste. Registrar resultados e limitações antes de aprovar a engine.

## Consequências
A stack permanece provisória até que os experimentos sejam executados e documentados.
