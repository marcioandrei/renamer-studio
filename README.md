# Renamer-Studio

**Renomeador de Arquivos e Pastas em Lote — Versão 2.0 (.NET 9 / WPF)**  
**Autor:** Prof. Dr Márcio Andrei Guimarães  
**Direitos autorais:** Copyright © 2026 Márcio Andrei Guimarães. Todos os direitos reservados.

---

## Visão Geral

O **Renamer-Studio** é a evolução em **C# / .NET 9 / WPF** do *Renomeador de Arquivos em Lote* (v1.2), projetado para renomear grandes lotes de arquivos e pastas no Windows com total segurança, prévia instantânea com destaque visual de diferenças (*diff*) e controle preciso por posição.

### Principais Funcionalidades

- **9 tipos de regras combináveis (aplicadas de cima para baixo):**
  1. **Por posição:** substitui ou remove trechos do Xº ao Yº caractere (contando do início ou do fim).
  2. **Trocar texto:** substitui ocorrências com opção de diferenciar maiúsculas/minúsculas e **Expressões Regulares (Regex)** com validação em tempo real.
  3. **Inserir:** adiciona texto no início, no fim, após uma posição ou antes dos últimos *N* caracteres.
  4. **Espaços:** remover todos, substituir por caractere, inserir ou remover espaço em posição específica (só apaga se for espaço).
  5. **Numeração:** sequencial configurável (início, passo, zeros à esquerda, prefixo/sufixo, posição, exemplo ao vivo e **reinício automático da contagem em cada pasta** por padrão), seguindo a ordem da lista e ignorando itens desmarcados.
  6. **Maiúsculas / Minúsculas:** `MAIÚSCULAS`, `minúsculas`, estilo frase, todas as palavras e **Título Inteligente PT-BR** (mantém preposições/artigos como *de, da, do, em, para* em minúsculas).
  7. **Limpeza:** remove acentos/diacríticos, limpa sufixos do Windows (` - Cópia`, ` (1)`, ` - Copy`), reduz espaços/separadores repetidos e remove espaços nas pontas.
  8. **Datas / EXIF:** insere data de modificação, criação, data atual ou **data EXIF de captura de fotos** (JPEG/TIFF) com formato personalizável e fallback opcional.
  9. **Extensão:** padroniza extensões (`.JPG` → `.jpg`) ou troca extensões específicas (`.jpeg` → `.jpg`) com segurança mesmo com a extensão protegida para as demais regras.

- **Produtividade e Ergonomia:**
  - **Régua de posições interativa:** alterna entre *Nome original*, *Após todas as regras* e *Até a regra selecionada*; permite **clicar e arrastar** sobre os caracteres para preencher as posições automaticamente.
  - **Edição por duplo clique** e **checkbox liga/desliga** em cada regra da lista.
  - **Arrastar e soltar (Drag & Drop)** de uma ou **várias pastas** (carrega automaticamente os arquivos internos quando *Pastas* está desmarcado, ou as próprias pastas quando marcado), arquivos individuais, histórico de **pastas recentes**, botão **Limpar lista** e botão para abrir no Explorer.
  - **Ordenação numérica natural** (`cap1`, `cap2`, …, `cap10`), ordenação por coluna e **reordenação manual (▲/▼)** para definir exatamente a sequência de numeração.
  - **Modo Subpastas** e opção de **renomear pastas** além de arquivos.
  - **Tema Claro e Tema Escuro** (estilo Windows 11, alternável com um clique) e suporte nativo a High-DPI.
  - **Conjuntos de regras (`.regras`)** em JSON, com **importação compatível de arquivos XML da v1.2**.

- **Segurança e Rastreabilidade:**
  - **Prévia com *diff* colorido** destacando exatamente os trechos inseridos/alterados.
  - **Detecção automática de problemas:** nomes duplicados (inclusive com arquivos fora do filtro), nomes vazios, caracteres proibidos (`\ / : * ? " < > |`), espaço/ponto final, **nomes reservados do Windows** (`CON`, `NUL`, `COM1`…) e **caminhos acima de 260 caracteres**.
  - **Renomeação em duas fases** (suporta trocas `A ↔ B` e mudança apenas de caixa) com **reversão automática (rollback)** em caso de erro.
  - **Histórico persistente:** permite desfazer a última renomeação — ou qualquer lote anterior pela janela **Histórico...** — mesmo após fechar e reabrir o programa.
  - **Exportar CSV** (*Antes → Depois* em UTF-8 com BOM, pronto para o Excel).

---

### Documentação e Manual Completo

- 📖 **[Manual de Uso Completo (Markdown)](docs/MANUAL.md)** — com 15 capturas reais do aplicativo, comparativo v1.2 vs. v2.0, guia das duas versões de executável e 15 receitas prontas.
- 📄 **[Manual de Uso Completo (PDF diagramado)](docs/Manual_RenamerStudio.pdf)** — edição editorial em A4 pronta para leitura ou impressão.

---

## Estrutura do Projeto

```text
renamer-studio/
├── RenamerStudio.sln
├── src/
│   ├── RenamerStudio.Core/      # Motor de regras, validações, EXIF, 2-fases, presets, histórico e CSV
│   └── RenamerStudio.App/       # Interface desktop WPF (.NET 9), temas Claro/Escuro e régua interativa
├── tests/
│   └── RenamerStudio.Tests/     # Suíte automatizada xUnit (56 testes)
├── scripts/
│   └── publish.ps1              # Gera executável distribuível (leve ou independente)
├── docs/
│   ├── MANUAL.md                # Manual de uso v2.0 (Markdown)
│   ├── Manual_RenamerStudio.pdf # Manual de uso v2.0 (PDF editorial)
│   ├── gerar_pdf.ps1            # Regera o PDF automaticamente a partir do MANUAL.md
│   ├── imagens/                 # Capturas reais do aplicativo usadas no manual
│   ├── pdf/                     # Capa e folha de estilos editorial do PDF
│   └── legado-v1.2/             # Histórico e manual da versão anterior (v1.2)
├── LICENSE
└── README.md
```

---

## Como Compilar, Testar e Gerar o Executável

**Requisitos:** Windows 10 ou 11 e [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```powershell
# Compilar a solução completa
dotnet build RenamerStudio.sln -c Release

# Executar a suíte de testes automatizados
dotnet test tests/RenamerStudio.Tests/RenamerStudio.Tests.csproj

# Executar o aplicativo
dotnet run --project src/RenamerStudio.App/RenamerStudio.App.csproj
```

### Gerar o Executável (`.exe`)

```powershell
# Versão leve (arquivo único, requer .NET 9 Desktop Runtime)
.\scripts\publish.ps1 -Mode Lightweight

# Versão independente (arquivo único, não requer .NET 9 instalado)
.\scripts\publish.ps1 -Mode SelfContained

# Gerar ambas
.\scripts\publish.ps1 -Mode Both
```

---

## Direitos Autorais

Copyright © 2026 **Prof. Dr Márcio Andrei Guimarães**. Todos os direitos reservados.  
Consulte o arquivo [LICENSE](LICENSE) para detalhes.
