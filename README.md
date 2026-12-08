# Mão de Vaca (genovalv.iamstingy)

Calculadora offline de "qual compensa mais" para o corredor do supermercado.

## Objetivo
Acabar com a conta de cabeça entre embalagens diferentes (700 g vs 1 kg; 12 rolos × 30 m vs 4 rolos × 60 m). Comparação em < 10 s digitando, < 15 s por foto.

## Stack
.NET 11 MAUI (Native AOT) · Android API 37 (min 24) · SQLite (`sqlite-net-pcl`) · build Android em Docker (MS OpenJDK 25).

## Como executar
```bash
docker compose build
docker compose run --rm android-build
```
Build/run do app: A definir (após scaffold — 1ª change).

## Regras de domínio
Resumo PRD MVP v1.2:
- Tipos: peso (R$/kg), líquido (R$/L), unidade (R$/un), papel higiênico (R$/100 m de camada).
- 2 a 20 produtos; resultado instantâneo com ≥ 2 cartões completos.
- RN01–RN11: normalização, 2 casas na exibição, ranking sem reordenar cartões, % vs vencedor (1 casa), empate < 1%, decimal exato, OCR sempre editável.
