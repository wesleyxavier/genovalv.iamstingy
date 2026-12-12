# Changelog

Todas as alterações relevantes do aplicativo **Mão de Vaca (.NET 11 MAUI)** estão documentadas neste arquivo.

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
