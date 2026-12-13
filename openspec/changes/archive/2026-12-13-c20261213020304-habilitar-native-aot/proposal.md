# Proposal — Habilitar Native AOT no Build Android

## Why

O `AGENTS.md` define `.NET 11 + .NET MAUI, Native AOT` como stack do projeto, mas o [MaoDeVaca.App.csproj](file:///c:/Users/User/Documents/TI/Lavi/Web/Genova/src/PROJETOS/genovalv.iamstingy/src/MaoDeVaca.App/MaoDeVaca.App.csproj) ainda não habilita `<PublishAot>true</PublishAot>` para `Release`, gerando APKs com trimming padrão (`illink`) em vez de compilação Native AOT.

## What Changes

- Habilitar `<PublishAot>true</PublishAot>` (condicionado a `Release`) em `src/MaoDeVaca.App/MaoDeVaca.App.csproj` e `<IsAotCompatible>true</IsAotCompatible>` nos projetos de biblioteca (`Domain`, `Application`, `Infrastructure`, `Presentation`).
- Garantir que o container `android-build` (`Dockerfile`) possua os componentes necessários para Native AOT Android (`android-arm64` e `android-x64`).
- Resolver eventuais warnings de AOT/trimming em `sqlite-net-pcl`, `CommunityToolkit.Mvvm` e XAML bindings compilados.
- Atualizar comandos de build/publish APK em `README.md` e `AGENTS.md` e validar toda a suíte `MaoDeVaca.UnitTests` e `MaoDeVaca.E2ETests` com o APK Native AOT.

## Capabilities

### New Capabilities
- `native-aot-build`: compilação Native AOT para Android (`android-arm64` e `android-x64`) em `Release` com verificação E2E no emulador.

### Modified Capabilities
<!-- Nenhuma regra de negócio ou requisito de UI é alterado. -->

## Impact

- **Build / Infra:** `Dockerfile`, `src/MaoDeVaca.App/MaoDeVaca.App.csproj`, `src/MaoDeVaca.*/MaoDeVaca.*.csproj`.
- **Docs:** `AGENTS.md`, `README.md`.
- **Testes:** `MaoDeVaca.UnitTests` e `MaoDeVaca.E2ETests` validando o APK gerado com Native AOT.
