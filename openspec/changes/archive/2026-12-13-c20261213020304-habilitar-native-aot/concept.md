# Concept — Habilitar Native AOT no Build Android (`c20261213020304-habilitar-native-aot`)

## Visão

**Problema:** O build Android atual em `Release` usa trimming (`illink`) sem compilação Native AOT habilitada no `MaoDeVaca.App.csproj`.
**Solução:** Habilitar Native AOT (`<PublishAot>true</PublishAot>` em `Release`) para builds Android (`android-arm64` e `android-x64`), validar compatibilidade AOT em `SQLite`/`MAUI` e atualizar os comandos de build/E2E em Docker.
**Usuários-alvo:** Usuários finais do app no Android (menor tempo de inicialização e execução nativa offline).

## Mapa Funcional

```mermaid
mindmap
  root((Native AOT - Mão de Vaca))
    Configuração de Build
      PublishAot em Release Android
      Mapeamento android-arm64 e android-x64
      Zero warnings de AOT e trim
    Compatibilidade Runtime
      CommunityToolkit.Mvvm AOT-safe
      sqlite-net-pcl sem reflection dinâmica
      XAML compilado e DynamicResource
    Validação em Docker
      dotnet publish Release APK
      Testes Unitários e E2E no emulador
      Atualização do AGENTS.md e README.md
```

## Jornadas de Usuário

```mermaid
flowchart TD
    A([Ator: Desenvolvedor]) --> B[Configura PublishAot em Release no MaoDeVaca.App.csproj]
    B --> C[Executa dotnet publish APK em Docker]
    C --> D{Erros ou warnings AOT?}
    D -->|Sim| E[Ajusta anotações/rd.xml/bindings]
    E --> C
    D -->|Não| F[Instala APK AOT no emulador e roda E2E]
    F --> G([Fim])
```

## Arquitetura Macro

```mermaid
graph LR
    DEV([Desenvolvedor]) --> DOCKER[Docker android-build .NET 11 + NDK]
    DOCKER --> CSPROJ[MaoDeVaca.App.csproj PublishAot=true]
    CSPROJ --> APK[APK Native AOT arm64 / x64]
    APK --> EMU[android-emulator / Celular]
```

## Funcionalidades por Área

| Funcionalidade | Ator | Prioridade | Complexidade |
|---|---|---|---|
| Configuração `PublishAot` condicional em `Release` | Desenvolvedor | Alta | P |
| Verificação de compatibilidade AOT (`IsAotCompatible`, `sqlite-net-pcl`, XAML) | Desenvolvedor | Alta | M |
| Geração de APK `android-arm64` e `android-x64` via `dotnet publish` em Docker | Desenvolvedor | Alta | M |
| Validação E2E completa do APK Native AOT no emulador Android | Desenvolvedor | Alta | M |

## Viabilidade

- [x] A solução resolve o problema declarado
- [x] Não duplica funcionalidade já existente no sistema
- [x] Stack tecnológica disponível ou definida (.NET 11 + Android NDK no Docker)
- [x] Escopo é delimitável (sem mudança funcional de UI/negócio)
- [x] Estimativa de esforço é aceitável para o valor entregue

## Riscos Iniciais

| Risco | Probabilidade | Impacto | Mitigação |
|---|---|---|---|
| Warnings ou falhas de reflection em `sqlite-net-pcl` ou `MAUI` com `PublishAot` | Média | Alto | Testar fluxo completo (SQLite, temas, carrossel, roleta) no emulador Android via E2E |
| Aumento do tempo de build `Release` e necessidade do NDK no container `android-build` | Alta | Médio | Verificar `Dockerfile` e manter `Debug` sem `PublishAot` para iterar rápido |

## Fora de Escopo

- Alterações de layout, regras de negócio ou adição de OCR/câmera.
- Build iOS (requer macOS fora do container).
