# Spec: Redesign Tela Comparar

## Requirements

### REQ-1: Temas Dinâmicos

O app deve suportar 4 temas de cores aplicados dinamicamente ao `ResourceDictionary`.

- **REQ-1.1** O app deve definir os temas: `Lavanda`, `Lavanda + laranja`, `Vivo`, `Terracota`.
- **REQ-1.2** Cada tema deve definir ~50 variáveis de cor (bg, card, ink, muted, line, track, acc, win, btn, cta, save, bad, nav, visor, key, ov, wheel, cel).
- **REQ-1.3** A troca de tema deve atualizar todos os `StaticResource` da aplicação em tempo real.
- **REQ-1.4** O tema selecionado deve ser persistido no `Preferences.Default`.
- **REQ-1.5** O tema padrão é `Lavanda`.

### REQ-2: Tipografia

- **REQ-2.1** O app deve embutir as fontes `Baloo 2` (weights 700, 800) e `Nunito` (weights 600, 700, 800) como `MauiFont`.
- **REQ-2.2** Títulos, brand e badges devem usar `Baloo 2, SemiBold` (800).
- **REQ-2.3** Corpo, labels e botões devem usar `Nunito, SemiBold` (600-700).
- **REQ-2.4** O cupom/recibo deve usar fonte monoespaçada do sistema.

### REQ-3: Mascote SVG

- **REQ-3.1** A tela deve exibir um SVG de porco à esquerda do speech bubble.
- **REQ-3.2** O mascote deve ter 3 estados visuais: `idle` (ocioso), `think` (pensando), `win` (vencedor).
- **REQ-3.3** O estado `idle` é o padrão. O estado `think` aparece durante cálculo. O estado `win` aparece no resultado.
- **REQ-3.4** O speech bubble deve exibir título e texto dinâmicos com animação `pop`.
- **REQ-3.5** O mascote no modal de celebração deve ter animação `bounce`.

### REQ-4: Product Cards Redesign

- **REQ-4.1** Cada card deve ter 116px de largura, padding 7px 9px, border-radius 18px.
- **REQ-4.2** O card deve exibir: nome do produto, coroa SVG (se vencedor), texto por-unidade, barra de progresso, badge de texto.
- **REQ-4.3** A barra de progresso deve ter track cinza e fill verde (vencedor) ou vermelho (perdedor), com height 10px e border-radius 6px.
- **REQ-4.4** O card vencedor deve ter borda com cor do tema (win) e background claro (winBg).
- **REQ-4.5** O card ativo deve ter borda preta (ink).
- **REQ-4.6** Botões prev/next (44px circular) devem estar nas laterais dos cards.
- **REQ-4.7** Botão "+" (adicionar) deve aparecer no canto superior direito quando `CanAdd` for true.
- **REQ-4.8** Botão "×" (remover) deve aparecer no canto superior esquerdo do segundo produto em diante.

### REQ-5: Visor Escuro

- **REQ-5.1** O visor deve exibir dois botões grandes (Preço e Quantidade) com fundo escuro (ink).
- **REQ-5.2** Cada botão deve ter label superior (cor do tema) e valor grande em Baloo 2.
- **REQ-5.3** O botão ativo deve ter borda 3px com cor accent.
- **REQ-5.4** Modo papel deve exibir terceiro botão "Rolos".

### REQ-6: Teclado Numérico

- **REQ-6.1** O teclado deve ser um grid 4 colunas × 4 linhas.
- **REQ-6.2** Ordem das teclas: `7 8 9 / 4 5 6 / 1 2 3 / 0 C < OK`.
- **REQ-6.3** Tecla "OK" ocupa 2 colunas, cor de destaque (btn).
- **REQ-6.4** Teclas "C" e "<" têm background alternativo (keyAlt).
- **REQ-6.5** Cada tecla deve ter height 46px, border-radius 14px, sombra inferior.
- **REQ-6.6** Tecla "0" ocupa 2 colunas.

### REQ-7: Cupom/Recibo

- **REQ-7.1** O cupom deve ter fundo amarelado (#FFFEF8), border-radius superior, sombra superior.
- **REQ-7.2** Cabeçalho: "** CUPOM MÃO DE VACA **" com tracejado.
- **REQ-7.3** Cada linha exibe: letra do produto, texto por-unidade, badge "★ MELHOR" (se vencedor) ou diff % (se perdedor).
- **REQ-7.4** O cupom deve ser scrollável verticalmente.

### REQ-8: Navegação Inferior

- **REQ-8.1** A navegação deve ter 5 abas: Peso, Líquido, Unidade, Papel, Compr.
- **REQ-8.2** Cada aba deve ter ícone SVG e label.
- **REQ-8.3** A aba ativa deve ter background claro e texto escuro.
- **REQ-8.4** As abas devem ocupar a largura total com gap 4px.

### REQ-9: Modais

- **REQ-9.1** Modal de celebração: overlay escuro, confetti caindo (13 elementos), card central com porco animado, nome do vencedor, valor economizado, botão "Continuar".
- **REQ-9.2** Modal de seletor de tema: 4 opções com swatch de 3 cores, botão "Fechar".
- **REQ-9.3** Modal de cálculo: spinner SVG girando, texto "Calculando...".
- **REQ-9.4** Modal de confirmação (limpar/calcular sem): overlay, card com título, descrição, dois botões.

### REQ-10: Toast

- **REQ-10.1** O toast deve aparecer fixo no topo (70px), fundo escuro, texto branco.
- **REQ-10.2** Deve exibir mensagem e botão "Desfazer" (se aplicável).
- **REQ-10.3** Deve desaparecer automaticamente após 5 segundos.

### REQ-11: Animações

- **REQ-11.1** `pop`: scale 0.94 → 1.04 → 1 (350ms ease-out).
- **REQ-11.2** `bounce`: translateY -10px, rotate ±2° (900ms ease-in-out).
- **REQ-11.3** `press:active`: translateY 2px.
- **REQ-11.4** `prefers-reduced-motion`: desliga bounce, fall, spin, blink.

## Constraints

- C-1: Nenhuma regra de negócio depende da API `vscode` (não aplicável a MAUI, mas manter separação).
- C-2: A lógica de cálculo permanece no `ComparatorViewModel` e camadas inferiores.
- C-3: O redesign não altera `AutomationId` existentes sem aprovação prévia (impacto nos testes E2E).
- C-4: Native AOT deve permanecer compatível (evitar reflection em tempo de execução para temas).
- C-5: Offline-first: nenhum recurso de design depende de rede (fontes embutidas).
