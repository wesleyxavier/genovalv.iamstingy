# Use Cases — Habilitar Native AOT

## UC-01: Gerar e validar APK Android com Native AOT em Docker

**Ator:** Desenvolvedor
**Tipo:** `Backend only` (Build / Infraestrutura de compilação e validação E2E)
**Pré-condição:** Container `android-build` configurado e código compilando em `Release`.

### Fluxo Principal
1. O desenvolvedor configura `PublishAot=true` em `Release` no `MaoDeVaca.App.csproj` e `IsAotCompatible=true` nos projetos referenciados.
2. O desenvolvedor executa `dotnet publish -f net11.0-android37 -c Release -r android-arm64` (e `android-x64`) dentro do container Docker `android-build`.
3. O SDK gera o APK com Native AOT sem erros nem warnings críticos de AOT/trim.
4. O desenvolvedor instala o APK `android-x64` no emulador Android e executa `MaoDeVaca.E2ETests` para validar SQLite, UI e fluxos completos em runtime AOT.

### Fluxos Alternativos
- **3a.** Falta de NDK ou ferramenta nativa no container → atualizar `Dockerfile` e reconstruir a imagem `maodevaca-android-build`.
- **4a.** Erro de reflection/trimming em runtime → adicionar `[DynamicallyAccessedMembers]` ou ajuste AOT-safe no código afetado.

### Cenários de Teste — Backend Unit
- **Given** a solução com `IsAotCompatible=true`
  **When** `dotnet test tests/MaoDeVaca.UnitTests/MaoDeVaca.UnitTests.csproj` é executado em Docker
  **Then** todos os testes unitários passam sem warnings de incompatibilidade AOT.

### Cenários de Teste — Backend Integração
- **Given** o APK `android-x64` gerado via `dotnet publish` com `PublishAot=true`
  **When** o APK é instalado no `android-emulator` e `MaoDeVaca.E2ETests` é executado
  **Then** todos os testes E2E passam com `0` falhas.
