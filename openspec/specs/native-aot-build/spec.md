# native-aot-build Specification

## Purpose

TBD - created by archiving change c20261213020304-habilitar-native-aot. Update Purpose after archive.

## Requirements

### Requirement: Compilação Native AOT habilitada em Release Android
O projeto `MaoDeVaca.App` SHALL habilitar `<PublishAot>true</PublishAot>` para builds `Release` destinados a Android (`net11.0-android37`), mantendo `Debug` sem AOT para desenvolvimento rápido.

#### Scenario: Publish Release Android com Native AOT para arm64 e x64
- **WHEN** o comando de publish `Release` é executado em Docker para `-r android-arm64` ou `-r android-x64` com `-p:AndroidPackageFormat=apk`
- **THEN** o APK assinado é gerado com Native AOT habilitado e `0` erros de compilação ou linking nativo.

### Requirement: Compatibilidade runtime completa sob Native AOT
Todas as bibliotecas da solução (`Domain`, `Application`, `Infrastructure`, `Presentation`) e a UI MAUI SHALL operar sem falhas de reflection ou ausência de metadados sob Native AOT, preservando persistência SQLite, troca de temas, cálculos e animações.

#### Scenario: Execução da suíte E2E completa no APK Native AOT
- **WHEN** o APK `android-x64` compilado com Native AOT é instalado no emulador Android e a suíte `MaoDeVaca.E2ETests` é executada
- **THEN** todos os testes E2E passam sem exceções de runtime ou regressões visuais/funcionais.
