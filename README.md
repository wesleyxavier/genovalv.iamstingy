# Mão de Vaca (genovalv.iamstingy)

Calculadora offline de "qual compensa mais" para o corredor do supermercado.

## Objetivo
Acabar com a conta de cabeça entre embalagens diferentes (700 g vs 1 kg; 12 rolos × 30 m vs 4 rolos × 60 m). Comparação em < 10 s digitando, < 15 s por foto.

## Stack
.NET 11 MAUI (Clean Architecture + MVVM via `CommunityToolkit.Mvvm`, Native AOT friendly) · Android API 37 (min 24) · SQLite (`sqlite-net-pcl`) · xUnit + Appium E2E · build Android em Docker (MS OpenJDK 25).

## Como executar
```bash
docker compose build
docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet test tests/MaoDeVaca.UnitTests/MaoDeVaca.UnitTests.csproj"
docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet publish src/MaoDeVaca.App/MaoDeVaca.App.csproj -f net11.0-android37 -c Release -r android-arm64 -p:AndroidPackageFormat=apk"
```

### Testes E2E
O emulador vem de `docker-composes/AndroidEmulator`, fora deste repositório. O serviço `kvm-init` dele é obrigatório.

```bash
docker compose -f ../../../../../docker-composes/AndroidEmulator/docker-compose.yml up -d
docker compose run --rm -e USER=root -e LOGNAME=root android-build bash -c "dotnet publish src/MaoDeVaca.App/MaoDeVaca.App.csproj -f net11.0-android37 -c Release -r android-x64 -p:AndroidPackageFormat=apk"
docker cp src/MaoDeVaca.App/bin/Release/net11.0-android37/android-x64/publish/com.genovalv.maodevaca-Signed.apk android-emulator:/tmp/maodevaca.apk
docker exec android-emulator adb uninstall com.genovalv.maodevaca
docker run --rm --network androidemulator_default -v "${PWD}:/src" -v maodevaca-nuget:/root/.nuget/packages maodevaca-android-build dotnet test tests/MaoDeVaca.E2ETests/MaoDeVaca.E2ETests.csproj
```

- Espere o Android terminar o boot (tela inicial em `http://localhost:6080`).
- O `adb uninstall` falha quando o app não está instalado; ignore o erro.
- A assinatura de debug muda a cada container, por isso a desinstalação.
- Os comandos valem no checkout principal. Num worktree, ajuste o `-f` e use `docker compose -p genovalviamstingy run` para reaproveitar o volume do Android SDK.

## Regras de domínio
Resumo PRD MVP v1.2 + Fase 1:
- Tipos: peso (`R$/kg`), líquido (`R$/L`), unidade (`R$/un`), papel higiênico (`R$/100 m de camada` ou `R$/100 m`), comprimento (`R$/m` e `R$/100 m`).
- 2 a 20 produtos (`Produto A`..`Produto T`); resultado instantâneo com ≥ 2 cartões completos.
- RN01–RN10: normalização, 2 casas na exibição, ranking sem reordenar cartões, % vs vencedor (1 casa), empate < 1%, decimal exato.
- Limpar Tudo com Desfazer (5 s), persistência offline em SQLite (`sqlite-net-pcl`) e tema claro/escuro.

## Arquitetura e Release
- **Camadas:** `MaoDeVaca.Domain` → `MaoDeVaca.Application` → `MaoDeVaca.Infrastructure` / `MaoDeVaca.Presentation` → `MaoDeVaca.App`.
- **Casos de uso entregues (OpenSpec):** UC01 (`card-management`), UC02 (`comparison-type-selection`), UC03 (`price-comparison-ranking`), UC04 (`toilet-paper-comparison`), UC05 (`clear-and-undo`), UC06 (`offline-persistence-and-theme`).
- **Segurança:** `MaoDeVaca.Infrastructure` fixa as bibliotecas nativas do SQLite em `2.1.14` (`CVE-2025-6965`).
- **Histórico:** veja [CHANGELOG.md](CHANGELOG.md).
- **Nota E2E:** a suíte `MaoDeVaca.E2ETests` (`Appium.WebDriver`) exige emulador Android com `/dev/kvm`; veja "Testes E2E".
