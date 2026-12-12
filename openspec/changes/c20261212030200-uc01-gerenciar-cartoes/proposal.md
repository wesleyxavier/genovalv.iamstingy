# Proposal

## Why

O aplicativo Mão de Vaca ainda não possui a solução .NET 11 MAUI estruturada nem o fluxo inicial de gerenciamento de cartões de comparação (UC01). Sem essa base com Clean Architecture, MVVM e infraestrutura E2E no container Docker, os demais casos de uso de cálculo, papel higiênico, limpeza e SQLite não podem ser implementados com TDD e validados ponta a ponta no Android.

## What Changes

- Criar a solution `MaoDeVaca.sln` seguindo Clean Architecture + MVVM (`CommunityToolkit.Mvvm`) para .NET 11 MAUI (`net11.0-android37`, `SupportedOSPlatformVersion` 24):
  - `src/MaoDeVaca.Domain`: entidades, constantes (`MinCards = 2`, `MaxCards = 20`) e formatador de rótulos (`Produto A` .. `Produto T`).
  - `src/MaoDeVaca.Application`: sessão/casos de uso de gerenciamento de cartões (`Initialize`, `AddCard`, `RemoveCard`, `CanAdd`, `CanRemove`).
  - `src/MaoDeVaca.Infrastructure`: módulo de infraestrutura e repositório em memória inicial para isolamento de domínio/aplicação.
  - `src/MaoDeVaca.App`: projeto .NET MAUI Android com `MainPage`, `ProductCardView`, `ComparatorViewModel`, `ProductCardViewModel` e `AutomationId`s para Appium.
  - `tests/MaoDeVaca.UnitTests`: suíte `xUnit` cobrindo 100% das regras de UC01 via TDD.
  - `tests/MaoDeVaca.E2ETests`: suíte `xUnit` + `Appium.WebDriver` conectando no container `android-emulator` para validar UC01 ponta a ponta.
- Implementar UC01 (Gerenciar cartões na comparação):
  - Iniciar com 2 cartões (`Produto A` e `Produto B`).
  - Permitir adicionar até 20 cartões (`Produto A` .. `Produto T`), ocultando o botão ao atingir 20.
  - Permitir remover apenas a partir do 3º cartão (índice >= 2) e nunca abaixo de 2 cartões.

## Capabilities

### New Capabilities
- `card-management`: Gerenciamento da lista de cartões de comparação (mínimo 2, máximo 20, rotulagem `Produto A..T` e regras de adição/remoção).

### Modified Capabilities
<!-- Nenhuma capability existente modificada. -->

## Impact

- Novo código na raiz do repositório (`MaoDeVaca.sln`, `src/`, `tests/`).
- Docker build em [docker-compose.yml](../../../docker-compose.yml) passará a compilar e testar a solution .NET 11 MAUI e gerar APK para testes E2E no container `android-emulator`.
- `README.md` e `AGENTS.md` serão atualizados com os comandos concretos de build, testes unitários e E2E.
