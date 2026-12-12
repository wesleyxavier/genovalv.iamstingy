# Design

## Context

Consolidação da entrega `v1.0.0` cobrindo as 6 specs arquivadas (`card-management`, `comparison-type-selection`, `price-comparison-ranking`, `toilet-paper-comparison`, `clear-and-undo`, `offline-persistence-and-theme`).

## Goals / Non-Goals

**Goals:**
- Padronizar versão semântica `1.0.0` no projeto MAUI e gerar `CHANGELOG.md`.
- Promover `develop` para `main` via PR e publicar GitHub Release `v1.0.0` (com notas transparentes sobre o status de testes unitários, APK Release e bloqueio `/dev/kvm` do emulador no host WSL2).

**Non-Goals:**
- Alteração de regras de negócio ou adição de novas funcionalidades (OCR/câmera permanece fora do escopo desta release).

## Decisions

1. **Semantic Versioning `v1.0.0`:**
   - `ApplicationDisplayVersion` ajustado para `1.0.0` e `ApplicationVersion` mantido em `1`.
   - `skip_specs: true` em `.openspec.yaml`, pois nenhuma regra de comportamento mudou nesta change de empacotamento/release.

## Risks / Trade-offs

- [Suíte E2E Appium não executada no emulador no host WSL2] → Documentar explicitamente no `CHANGELOG.md`, no corpo do PR de release e nas notas da Release `v1.0.0` que a execução no emulador depende de `/dev/kvm` ou dispositivo físico Android via ADB.
