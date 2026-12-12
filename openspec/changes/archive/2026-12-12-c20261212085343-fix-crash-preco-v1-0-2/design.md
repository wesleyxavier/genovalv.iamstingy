# Design

## Context

O setter `ProductCardViewModel.PriceText` reformata o texto dentro do `TextChanged` do `Entry`. No Android, o `EmojiTextWatcher` (AndroidX `emoji2`) processa depois um intervalo que já não existe e lança a exceção. O trace passa por `NumberKeyListener.onKeyDown`.

Os testes E2E usam `MobileBy.AccessibilityId` (`content-desc`). O MAUI publica o `AutomationId` como `resource-id`.

## Goals / Non-Goals

**Goals:**
- Digitação sem crash e com valor correto.
- Suíte E2E verde no emulador.

**Non-Goals:**
- Mudar a regra de centavos ou o ViewModel.
- Mudar o layout.

## Decisions

**Desligar o `EmojiCompat` nos `Entry` numéricos** (`EntryHandler.Mapper`) **e mover o cursor para o fim** após reformatar o `Preço`. Campos numéricos não precisam de emoji.

Alternativas rejeitadas:
- Adiar a reformatação no ViewModel: leva detalhe de Android para `MaoDeVaca.Presentation`.
- Remover a máscara de centavos: muda o comportamento especificado.
- Desligar `emoji2` no app inteiro: alcance maior que o necessário.

**Testes E2E:** buscar por `resource-id`; rolar até o elemento antes de ler; limpar os dados do app antes de cada teste; desligar o paralelismo do xUnit, pois há um único emulador.

## Evidência

Testes em 2026-12-12, em emulador Android 14 `x86_64`, APK Release:

| Verificação | Resultado |
|---|---|
| `1.0.1`, teclado na tela | crash no segundo dígito |
| Cópia com as duas correções do app | `0,08` → `0,83` → `8,33`, sem crash |
| E2E na `1.0.1`, sem ajustes | 0/13 (sessões em paralelo, depois busca errada) |
| E2E com busca corrigida e correção do app | 4/13, nenhum crash |

As duas correções do app foram testadas juntas. A necessidade de cada uma não foi isolada.

Falhas restantes:
- 7 esperas sem encontrar o elemento ou rolagens sem sucesso. Hipótese: elemento fora da tela.
- 1 asserção `False` que recebeu `True` (`ToiletPaperE2ETests`, linha 95). Hipótese: estado `Papel hig.` salvo pelo teste anterior.
- 1 falha em `FindOrScroll` (`PersistenceAndThemeE2ETests`).

## Risks / Trade-offs

- [As hipóteses dos testes estarem erradas e revelarem outro defeito no app] → Parar, relatar e pedir decisão antes de ampliar o escopo.
- [O crash ter outro comportamento em `arm64` ou em celular] → Registrar que a verificação foi feita em emulador `x86_64`.
- [A assinatura de debug muda a cada container] → Desinstalar o app do emulador antes de instalar outro APK.

## Migration Plan

Publicar `1.0.2` sobre a `1.0.1`. O banco local não muda. Rollback: reverter o merge.
