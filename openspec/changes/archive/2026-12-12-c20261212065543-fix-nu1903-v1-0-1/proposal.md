# Proposal

## Why

A versão `1.0.0` publicada empacota `SQLitePCLRaw.lib.e_sqlite3` `2.1.11`. Esse pacote tem vulnerabilidade de severidade alta (`NU1903`, [GHSA-2m69-gcr7-jv3q](https://github.com/advisories/GHSA-2m69-gcr7-jv3q), `CVE-2025-6965`).

## What Changes

- Fixar `SQLitePCLRaw.lib.e_sqlite3` e `SQLitePCLRaw.lib.e_sqlite3.android` em `2.1.14` em `MaoDeVaca.Infrastructure`.
- Adicionar teste unitário que exige SQLite `3.50.2` ou superior.
- Publicar a versão `1.0.1`: `ApplicationDisplayVersion` `1.0.1`, `ApplicationVersion` `2`, `CHANGELOG.md`, `README.md`, tag e GitHub Release.

## Capabilities

### New Capabilities

Nenhuma.

### Modified Capabilities

Nenhuma. O comportamento do app não muda. A change declara `skip_specs: true`.

## Impact

- **Dependências:** duas referências diretas novas em `MaoDeVaca.Infrastructure.csproj`. O binário nativo `libe_sqlite3.so` muda.
- **Dados:** nenhuma mudança de schema.
- **Fora do escopo:** execução E2E (o host não tem `/dev/kvm`), atualização do `sqlite-net-pcl` e anexo do APK à release.
