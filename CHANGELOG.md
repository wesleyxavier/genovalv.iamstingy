# Changelog

Todas as alterações relevantes do aplicativo **Mão de Vaca (.NET 11 MAUI)** estão documentadas neste arquivo.

## [1.0.2] - 2026-12-12

### Fixed
- O app fechava ao digitar o segundo dígito do `Preço` pelo teclado numérico (`IllegalArgumentException` no `EmojiCompat`). O erro foi reproduzido na `1.0.1`; a `1.0.0` tem o mesmo código de entrada, mas não foi testada.
- Os testes E2E passam a localizar os elementos por `resource-id`, rolar a lista e começar com o app limpo.

### Verificação
- 14 testes E2E aprovados em emulador Android 14 `x86_64`. Sem teste em celular físico nem em `arm64`.

## [1.0.1] - 2026-12-12

### Segurança
- Corrige `CVE-2025-6965` ([GHSA-2m69-gcr7-jv3q](https://github.com/advisories/GHSA-2m69-gcr7-jv3q)): `SQLitePCLRaw.lib.e_sqlite3` e `lib.e_sqlite3.android` passam de `2.1.11` para `2.1.14` (SQLite `3.54.0`).

### Verificação na Release
- `MaoDeVaca.UnitTests`: 226/226 aprovados em Docker.
- APK Release `android-arm64` (`versionCode 2`): 0 erros e 0 warnings.
- `dotnet list package --vulnerable`: nenhum pacote vulnerável.
- `MaoDeVaca.E2ETests`: compilado; não executado (host sem `/dev/kvm`).
- Instalação em dispositivo Android: não executada.

## [1.0.0] - 2026-12-12

### Adicionado
- **Arquitetura Clean Architecture + MVVM (UC01):** Solution `MaoDeVaca.sln` dividida em `Domain`, `Application`, `Infrastructure`, `Presentation`, `App` (`net11.0-android37`, `minSdk 24`), `UnitTests` (`xUnit`) e `E2ETests` (`Appium.WebDriver`).
- **Gerenciar Cartões (UC01):** 2 a 20 cartões (`Produto A`..`Produto T`), adição controlada e remoção permitida apenas a partir do 3º cartão.
- **Seleção de Tipo de Comparação (UC02):** `Peso` (`g`, `kg`), `Líquido` (`ml`, `L`), `Unidade` (`un`), `Papel hig.` e `Comprimento` (`cm`, `m`), preservando preços e resetando medidas ao trocar de tipo.
- **Cálculo Decimal Exato e Ranking Instantâneo (UC03):** normalização de custos (RN01–RN02), aritmética decimal exata (RN09), ranking estável sem reordenar cartões (RN04), diferença percentual (RN05), empate `< 1%` (RN06) e tratamento de cartões incompletos (RN07).
- **Papel Higiênico Camada x Metro (UC04):** cálculo de `R$/100 m de camada` e `R$/100 m` (RN10), rolos vazio = 1, seleção `Simples`/`Dupla` e alternância `Comparar por: Camada | Metro`.
- **Limpar Tudo com Desfazer (UC05):** limpeza rápida para 2 cartões vazios e snackbar `Cartões limpos` com botão `Desfazer` válido por 5 segundos via `IUndoTimer`.
- **Persistência SQLite e Tema Claro/Escuro (UC06):** repositório transacional `SqliteStateRepository` (`sqlite-net-pcl`) com sanitização na leitura e alternância persistida de tema (`UserAppTheme`).

### Verificação na Release
- `MaoDeVaca.UnitTests`: 225/225 testes unitários aprovados em Docker (`maodevaca-android-build`).
- `MaoDeVaca.App`: APK Release (`net11.0-android37`, `android-arm64`) compilado com 0 erros.
- `MaoDeVaca.E2ETests`: suíte Appium compilada com 0 erros e 0 avisos; execução no emulador `android-emulator` pendente de ambiente com `/dev/kvm` ou dispositivo físico Android via ADB.
