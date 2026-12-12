# Design

## Context

`MaoDeVaca.Infrastructure` referencia `sqlite-net-pcl` `1.9.172` e `SQLitePCLRaw.bundle_green` `2.1.11`. O bundle traz as bibliotecas nativas vulneráveis como dependências transitivas. O advisory marca versões `<= 2.1.11` e não informa versão corrigida. O NuGet publica `2.1.12`, `2.1.13` e `2.1.14` das duas bibliotecas. `bundle_green` para em `2.1.11`.

## Goals / Non-Goals

**Goals:**
- Zero pacotes vulneráveis em todos os projetos.
- SQLite `>= 3.50.2`, versão que corrige `CVE-2025-6965`.

**Non-Goals:**
- Trocar a biblioteca de persistência.
- Suportar iOS.

## Decisions

**Referência direta às bibliotecas nativas `2.1.14`.** O NuGet usa a referência direta no lugar da transitiva. A API e o código C# não mudam.

Alternativas rejeitadas:
- Trocar para `SQLitePCLRaw.bundle_e_sqlite3` `2.1.14`: `sqlite-net-pcl` continua a exigir `bundle_green`. Os dois bundles fornecem `SQLitePCLRaw.batteries_v2` e conflitam.
- Migrar para `SQLitePCLRaw` `3.x`: mudança de major sem necessidade para um patch.
- Suprimir `NU1903`: mantém a vulnerabilidade no app.

## Evidência

Teste em cópia descartável no container `maodevaca-android-build`, em 2026-12-12:

| Verificação | Resultado |
|---|---|
| Testes unitários | 226/226 (225 atuais + 1 sonda) |
| SQLite no host de teste | `3.54.0` |
| `libe_sqlite3.so` no APK `arm64-v8a` | `3.54.0` |
| Build do APK Release | 0 erros, 0 warnings |
| `dotnet list package --vulnerable` | nenhum pacote vulnerável |

## Risks / Trade-offs

- [O app não roda em dispositivo antes da release, pois o E2E está bloqueado] → Instalar o APK em um celular e conferir a persistência antes da tag. Se não houver celular, registrar a ausência no `CHANGELOG.md`.
- [A referência direta fica esquecida quando `sqlite-net-pcl` atualizar] → O teste de versão mínima detecta regressão. Remover o override quando a dependência transitiva for segura.

## Migration Plan

Publicar `1.0.1` sobre a `1.0.0`. Rollback: reverter o merge. O banco local continua compatível, pois o schema não muda.
