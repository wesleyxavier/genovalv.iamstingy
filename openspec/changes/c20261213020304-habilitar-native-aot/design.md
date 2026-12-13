# Technical Design — Habilitar Native AOT no Build Android

## Context

O projeto já utiliza `CommunityToolkit.Mvvm` (source-generated) e `sqlite-net-pcl` com `[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]` em `SqliteStateRepository`, além de `x:DataType` em XAML para compiled bindings. Contudo, `MaoDeVaca.App.csproj` ainda não habilita `PublishAot`.

## Goals / Non-Goals

**Goals:**
- Habilitar `<PublishAot>true</PublishAot>` exclusivamente para `$(Configuration) == 'Release'` em `MaoDeVaca.App.csproj`.
- Habilitar `<IsAotCompatible>true</IsAotCompatible>` nos `.csproj` de `Domain`, `Application`, `Infrastructure` e `Presentation` para análise estática de compatibilidade AOT já no build.
- Garantir que `Dockerfile` tenha todas as dependências NDK/Clang exigidas pelo Native AOT para `android-arm64` e `android-x64`.

**Non-Goals:**
- Habilitar Native AOT em `Debug` (manter iteratividade rápida no desenvolvimento).
- Alterar UI ou regras de negócio.

## Decisions

### 1. `PublishAot` condicional a `Release` via `dotnet publish`
- **Escolha:** Configurar `<PublishAot Condition="'$(Configuration)' == 'Release'">true</PublishAot>` em `MaoDeVaca.App.csproj` e padronizar a geração do APK final com `dotnet publish ... -f net11.0-android37 -c Release -r android-arm64 -p:AndroidPackageFormat=apk`.
- **Motivo:** No `.NET 11` para Android, `PublishAot` produz binário nativo completo na etapa de `publish`.

### 2. Análise estática `IsAotCompatible` nas bibliotecas
- **Escolha:** Ativar `<IsAotCompatible>true</IsAotCompatible>` nos projetos referenciados para detectar chamadas incompatíveis com AOT durante `dotnet build`.

## Risks / Trade-offs

- **Warnings/erros em dependências de terceiros (`sqlite-net-pcl`)** → Validar no emulador Android com a suíte E2E completa após o `publish`.
- **Ausência de NDK/workload AOT na imagem Docker atual** → Inspecionar e atualizar `Dockerfile` caso `dotnet publish` solicite pacotes/NDK adicionais.
