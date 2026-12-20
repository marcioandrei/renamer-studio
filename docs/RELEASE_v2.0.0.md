# Renamer-Studio v2.0.0

**Data de lançamento:** 18/12/2026  
**Tag sugerida no GitHub:** `v2.0.0`  
**Autor:** Prof. Dr Márcio Andrei Guimarães  
**Compatibilidade:** Windows 10 e Windows 11 (64 bits)

---

## Visão Geral

O **Renamer-Studio v2.0.0** marca a nova geração do *Renomeador de Arquivos em Lote* (v1.2), reescrito do zero em **C# 13 / .NET 9 / WPF** com interface moderna estilo Windows 11, arquitetura modular, 53 testes automatizados e um conjunto completo de recursos para renomeação segura em lote de arquivos e pastas.

---

## Principais Novidades da v2.0.0

### 9 Tipos de Regras Combináveis
- **Por posição:** substitui ou remove trechos do Xº ao Yº caractere (contando do início ou do fim).
- **Trocar texto + Regex *(novo)*:** substituição simples ou com **Expressões Regulares (.NET)**, grupos de captura (`$1`, `$2`…) e validação de sintaxe em tempo real.
- **Inserir:** adiciona texto no início, no fim, após uma posição ou antes dos últimos *N* caracteres.
- **Espaços:** remover todos, substituir por caractere, inserir ou remover espaço em posição específica com segurança.
- **Numeração:** sequencial configurável com exemplo ao vivo, **reinício automático da numeração em cada pasta** *(marcado por padrão)*, seguindo ordenação numérica natural (`cap1`, `cap2`, …, `cap10`), ordenação por coluna ou **ordem manual (`▲`/`▼`)** *(novo)*.
- **Maiúsculas / Minúsculas *(novo)*:** `MAIÚSCULAS`, `minúsculas`, estilo frase, todas as palavras e **Título Inteligente PT-BR** (mantém preposições/artigos como *de, da, do, em, para* em minúsculas).
- **Limpeza *(novo)*:** remove acentos/cedilha, limpa sufixos de cópia (` - Cópia`, ` (1)`, ` - Copy`), colapsa espaços/separadores repetidos e remove espaços nas pontas.
- **Datas / EXIF *(novo)*:** insere data de modificação, criação, data atual ou **data real de captura EXIF** (JPEG/TIFF) com fallback configurável.
- **Extensão *(novo)*:** padroniza ou troca extensões (`.JPG`/`.JPEG` → `.jpg`) de forma controlada mesmo mantendo *"Não alterar a extensão"* marcado para as demais regras.

### Produtividade e Interface Moderna
- **Tema Claro e Tema Escuro** alternáveis com 1 clique e suporte nativo a telas **High-DPI**.
- **Régua de posições interativa:** alterna entre *Nome original*, *Após todas as regras* e *Até a regra selecionada*, permitindo **clicar e arrastar** sobre os caracteres para preencher as posições automaticamente.
- **Edição por duplo clique** e **checkbox liga/desliga** individual em cada regra da lista.
- **Prévia com *diff* colorido** destacando exatamente os trechos adicionados ou alterados.
- **Arrastar e soltar (Drag & Drop)** de uma ou **várias pastas** (com *Pastas* desmarcado, carrega automaticamente os arquivos internos de cada pasta arrastada e exibe a coluna *Subpasta*; com *Pastas* marcado, lista as próprias pastas), arquivos individuais, histórico de **pastas recentes**, botão **Limpar lista** e botão para abrir a pasta no Explorer.
- **Subpastas e Pastas:** suporte opcional para renomeação recursiva em subpastas e renomeação dos nomes das próprias pastas.
- **Compatibilidade retroativa:** importa automaticamente conjuntos `.regras` em **XML gerados na v1.2**, além do novo formato JSON.

### Segurança e Rastreabilidade
- **Validação abrangente:** bloqueia nomes duplicados (inclusive colisões com arquivos fora do filtro), caracteres proibidos, espaço/ponto final, **nomes reservados do Windows** (`CON`, `PRN`, `AUX`, `NUL`, `COM1`–`COM9`, `LPT1`–`LPT9`) e **caminhos acima de 260 caracteres**.
- **Renomeação em duas fases com rollback automático:** suporta trocas cíclicas (`A ↔ B`) e mudança apenas de caixa; se qualquer arquivo falhar, todo o lote é revertido automaticamente.
- **Histórico persistente:** permite desfazer a última renomeação — ou qualquer lote anterior pela janela **Histórico...** — mesmo após fechar e reabrir o programa.
- **Exportar CSV:** gera relatório *Antes → Depois* em UTF-8 com BOM (abre diretamente no Excel com acentos corretos).

---

## Arquivos desta Release — Qual baixar?

Ambas as versões do executável possuem **exatamente as mesmas funcionalidades**, diferindo apenas no empacotamento do runtime .NET 9:

| Arquivo | Tamanho | Para quem é indicado |
|---|---|---|
| **`RenamerStudio-v2.0.0-win-x64-standalone.exe`** *(Recomendado)* | ~60,0 MB | **Versão Independente (Self-Contained):** arquivo único autocontido. Roda em qualquer Windows 10/11 (64-bit) **sem precisar instalar nada** — ideal para pendrive ou compartilhamento. |
| **`RenamerStudio-v2.0.0-win-x64-lightweight.exe`** | ~396 KB | **Versão Leve:** arquivo único ultracompacto e de abertura imediata. Requer o **.NET 9 Desktop Runtime** instalado no Windows. |
| **`Manual_RenamerStudio_v2.0.0.pdf`** | 2,66 MB | **Manual de Uso Completo (21 páginas):** guia editorial ilustrado com 16 capturas reais, comparativo v1.2 vs. v2.0 e 16 receitas prontas. |

---

## Como usar

1. Baixe o executável escolhido (não requer instalação).
2. Dê dois cliques para executar.
3. **Aviso do Windows SmartScreen:** por não possuir assinatura digital comercial, na primeira execução o Windows pode exibir *"O Windows protegeu o computador"*. Clique em **Mais informações → Executar assim mesmo**.

---

## Verificação de Integridade (SHA-256)

```text
367B16FD6938CFAE1AAEDF71AEEC944D9C914042F1F1F7B6E330067032F7FEE1  RenamerStudio-v2.0.0-win-x64-standalone.exe
FE43B20FE357D81BEAEAE31E1B5EFE627D020D2C29B2B7B2AF5573817939AD1F  RenamerStudio-v2.0.0-win-x64-lightweight.exe
C3E6F6EFA327FE206D3376BB8B74553B8FD96AB88A59DC9FADB11EC13AE2240E  Manual_RenamerStudio_v2.0.0.pdf
```

---

## Qualidade e Testes

- **56 testes automatizados (xUnit)** aprovados (0 falhas, 0 avisos) cobrindo todas as 9 regras, reinício de numeração por pasta, ordenação numérica natural, arraste de múltiplas pastas, contagem a partir do fim, validação de conflitos/nomes reservados, leitura EXIF, presets JSON/XML v1.2, rollback real em disco, histórico persistente e exportação CSV.

---

## Direitos Autorais

**Renamer-Studio v2.0.0** — Autor: **Prof. Dr Márcio Andrei Guimarães**  
Copyright © 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.  
Protegido pela Lei nº 9.610/1998 (Direitos Autorais) e pela Lei nº 9.609/1998 (Lei do Software). Consulte o arquivo `LICENSE`.
