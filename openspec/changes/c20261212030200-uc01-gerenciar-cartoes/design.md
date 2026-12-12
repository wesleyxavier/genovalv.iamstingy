# Design

## Context

Veja `proposal.md` para motivação. O projeto parte de um skeleton com Docker (`maodevaca-android-build` com .NET 11 + OpenJDK 25 + workload `maui-android`) e o container `android-emulator` (`budtmo/docker-android:emulator_14.0` + Appium 3.9.1) para execução E2E. Não há código `.NET` pré-existente; este design estabelece a Clean Architecture + MVVM e a infraestrutura de testes unitários e E2E reutilizada pelas próximas changes.

## Goals / Non-Goals

**Goals:**
- Estruturar `MaoDeVaca.sln` em 4 projetos de código (`Domain`, `Application`, `Infrastructure`, `App`) e 2 projetos de testes (`UnitTests`, `E2ETests`).
- Garantir execução 100% offline, compatível com Native AOT (sem reflexão dinâmica desnecessária; `CommunityToolkit.Mvvm` via source generators).
- Manter separação estrita: `Domain` sem dependências externas; `Application` dependendo apenas de `Domain`; `Infrastructure` implementando portas da `Application`; `App` (MAUI) compondo UI/ViewModels e DI.
- Expor `AutomationId`s estáveis na UI MAUI para testes E2E via `Appium.WebDriver`.

**Non-Goals:**
- Cálculo de preço/ranking, troca de tipo, papel higiênico, limpar tudo/desfazer e persistência SQLite ficam para as changes UC02–UC06.
- OCR/câmera e iOS estão fora do escopo.

## Decisions

1. **Separação de Projetos Clean Architecture + MVVM:**
   - `MaoDeVaca.Domain`: modelos imutáveis/registros, constantes (`MinCards = 2`, `MaxCards = 20`) e `ProductLabelFormatter` (`Produto A..T`).
   - `MaoDeVaca.Application`: `IComparatorSession`, `ComparatorSession` e comandos/casos de uso de cartões (`AddCard`, `RemoveCard`, `CanAdd`, `CanRemove`).
   - `MaoDeVaca.Infrastructure`: `InMemoryStatePlaceholder` / registro de DI inicial (`AddInfrastructure()`), preparado para receber `sqlite-net-pcl` em UC06 sem alterar `Domain`/`Application`.
   - `MaoDeVaca.App`: MAUI .NET 11 (`net11.0-android37`), `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`), `MainPage`, `ComparatorViewModel`, `ProductCardViewModel`.
   - *Alternativa descartada:* projeto único MAUI sem camadas, que acoplaria regras de domínio à plataforma Android e dificultaria testes `xUnit` rápidos em container sem emulador.

2. **Testes Unitários (TDD) vs E2E (Appium):**
   - `MaoDeVaca.UnitTests` (`net11.0`, `xUnit` + `Moq`) testa `Domain`, `Application` e `ViewModel` diretamente no SDK `.NET 11` dentro de `maodevaca-android-build` com `dotnet test`.
   - `MaoDeVaca.E2ETests` (`net11.0`, `xUnit` + `Appium.WebDriver`) executa contra o servidor Appium no container `android-emulator` (driver `UiAutomator2`), instalando e abrindo o APK compilado em `net11.0-android37` (`android-arm64`).
   - *Plano Macro E2E (UC01):* compilar APK -> iniciar `e2e_arm64` + `appium` -> instalar APK -> validar `Produto A` e `Produto B` visíveis sem botão remover -> tocar `AddProductButton` -> validar `Produto C` visível com `RemoveCardButton_2` -> tocar `RemoveCardButton_2` -> validar remoção e retorno a 2 cartões.
   - *Plano Submacro TDD (UC01):* Red (testes de constantes, `ProductLabelFormatter`, `ComparatorSession` e `ComparatorViewModel`) -> Green (implementação mínima) -> Refactor (limpeza e cobertura 100%).

## Risks / Trade-offs

- [Emulador ARM64 em QEMU sem KVM tem boot mais lento] → Usar system image `android-34;aosp_atd;arm64-v8a` (Automated Test Device) e timeouts explícitos de espera no Appium (`WebDriverWait`).
- [Native AOT em MAUI Android pode podar tipos usados por binding] → Usar `[ObservableProperty]` / `[RelayCommand]` (source generators) e bindings tipados (`x:DataType`) em XAML ou UI C# fortemente tipada.
