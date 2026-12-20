# Manual de Uso: Renamer-Studio

**Versão 2.0** · Autor: **Prof. Dr Márcio Andrei Guimarães**  
Copyright © 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

---

## Sumário

- [Introdução](#introdução)
- [As duas versões e a evolução do software](#as-duas-versões-e-a-evolução-do-software)
- [Requisitos e instalação](#requisitos-e-instalação)
- [Visão geral da janela](#visão-geral-da-janela)
- [Tema claro e tema escuro](#tema-claro-e-tema-escuro)
- [Primeiros passos e conceitos fundamentais](#primeiros-passos-e-conceitos-fundamentais)
- [Regra por posição](#regra-por-posição)
- [Regra trocar texto e expressões regulares](#regra-trocar-texto-e-expressões-regulares)
- [Regra inserir](#regra-inserir)
- [Regras de espaços](#regras-de-espaços)
- [Regra de numeração](#regra-de-numeração)
- [Regra maiúsculas e minúsculas](#regra-maiúsculas-e-minúsculas)
- [Regra de limpeza](#regra-de-limpeza)
- [Regra datas e metadados EXIF](#regra-datas-e-metadados-exif)
- [Regra de extensão](#regra-de-extensão)
- [Régua interativa de posições](#régua-interativa-de-posições)
- [Combinando editando e salvando regras](#combinando-editando-e-salvando-regras)
- [Segurança conflitos histórico persistente e CSV](#segurança-conflitos-histórico-persistente-e-csv)
- [Receitas prontas](#receitas-prontas)
- [Perguntas frequentes e solução de problemas](#perguntas-frequentes-e-solução-de-problemas)
- [Direitos autorais](#direitos-autorais)

---

## Introdução

O **Renamer-Studio** é um aplicativo desktop moderno para Windows desenvolvido para renomear grandes conjuntos de arquivos — e opcionalmente pastas e subpastas — de uma só vez, combinando regras simples em sequência.

Com ele você pode, por exemplo:

- substituir ou apagar caracteres em posições exatas (contando do início ou do fim do nome);
- trocar trechos de texto simples ou usar **Expressões Regulares (Regex)**;
- inserir prefixos, sufixos ou textos em qualquer posição;
- remover, substituir, inserir ou apagar espaços com precisão;
- numerar arquivos em sequência (`Aula_01`, `Aula_02`…) por nome, data ou ordem manual;
- padronizar maiúsculas e minúsculas com **Título Inteligente em português**;
- limpar acentos, espaços/separadores repetidos e sufixos como ` - Cópia` e ` (1)`;
- inserir datas de modificação, criação ou a **data real EXIF** de fotografias;
- padronizar extensões (`.JPG` → `.jpg`) sem abrir mão da proteção da extensão;
- salvar conjuntos de regras, exportar relatórios em CSV e **desfazer lotes mesmo depois de fechar o programa**.

Nenhuma alteração é feita no disco enquanto você monta as regras: a tabela exibe uma **prévia ao vivo com destaque colorido das diferenças (diff)**, e a renomeação só ocorre após confirmação explícita.

## As duas versões e a evolução do software

O projeto possui uma trajetória clara em **duas gerações principais** — e, na versão 2.0 atual, é distribuído em **duas versões de executável** pensadas para diferentes cenários de uso.

### Evolução da v1.2 para o Renamer-Studio v2.0

A primeira geração (*Renomeador de Arquivos em Lote v1.2*) foi construída em C# 5 com Windows Forms sobre o .NET Framework 4, priorizando simplicidade e um executável compacto (~23 KB). A segunda geração (**Renamer-Studio v2.0**) foi reescrita do zero em **C# 13 / .NET 9 / WPF**, com arquitetura modular, 56 testes automatizados e um conjunto amplo de novos recursos:

| Aspecto | v1.2 (RenomeadorLote) | v2.0 (Renamer-Studio) |
|---|---|---|
| **Tecnologia e visual** | C# 5 · Windows Forms (.NET Framework 4) | C# 13 · WPF (.NET 9), estilo Windows 11, High-DPI nativo |
| **Temas visuais** | Apenas tema clássico claro | **Modo Claro** e **Modo Escuro** alternáveis com 1 clique |
| **Tipos de regras** | 5 (Posição, Trocar, Inserir, Espaços, Numeração) | **9 regras** (+ Regex, Maiúsculas PT-BR, Limpeza, Datas/EXIF, Extensão) |
| **Edição de regras** | Remover e recriar | **Duplo clique para editar** + **checkbox liga/desliga** por regra |
| **Régua de posições** | Somente nome original, apenas visualização | **Original / Após regras / Até regra selecionada** + **clique e arraste** |
| **Prévia na tabela** | Texto inteiro em verde | **Diff colorido** destacando exatamente o que mudou |
| **Entrada de arquivos** | Uma pasta por vez | **Drag & Drop** (1 ou várias pastas/arquivos), pastas recentes, **Subpastas**, **Pastas** e **Limpar lista** |
| **Ordem para numeração** | Colunas Nome e Modificado em | **Ordem numérica natural** (`cap1`, `cap2`, …, `cap10`), Modificado, EXIF, Tamanho, Subpasta e **ordem manual (`▲`/`▼`)** |
| **Desfazer (Undo)** | Apenas o último lote, enquanto aberto | **Histórico persistente** entre sessões + janela *Histórico...* |
| **Relatórios e validação** | Conflitos e caracteres proibidos | + **Exportar CSV**, **nomes reservados** (`CON`, `NUL`…) e **limite de 260 chars** |
| **Conjuntos `.regras`** | XML | JSON moderno com **importação automática dos XML da v1.2** |

> **Compatibilidade preservada:** se você já possui arquivos `.regras` salvos na versão 1.2 (em XML), o Renamer-Studio v2.0 reconhece e importa esses arquivos automaticamente ao clicar em **Carregar regras...**.

### As duas versões do executável (Leve vs. Independente)

O **Renamer-Studio v2.0** é disponibilizado em **duas opções de arquivo único (`RenamerStudio.exe`)**, geradas pelo mesmo código-fonte e com **exatamente as mesmas funcionalidades**:

| Característica | Versão Leve (`win-x64-lightweight`) | Versão Independente (`win-x64-standalone`) |
|---|---|---|
| **Tamanho do `.exe`** | **~401 KB** (arquivo único) | **~60 MB** (arquivo único) |
| **Pré-requisito no Windows** | Exige **.NET 9 Desktop Runtime** instalado | **Nenhum** — o runtime .NET 9 já vem embutido |
| **Abertura inicial** | Muito rápida (~2 s mesmo com muitas fontes) | Primeira abertura extrai o runtime (~5 s); seguintes rápidas |
| **Melhor cenário de uso** | Computador pessoal ou laboratório onde o .NET 9 já está instalado | Pendrive, envio a colegas ou PCs sem permissão para instalar runtimes |

> **Qual escolher?** Se você pretende usar o programa em computadores variados ou enviá-lo a outras pessoas sem se preocupar com pré-requisitos, escolha a **Versão Independente (Self-Contained)**. Para uso local em máquinas com o .NET 9 já presente, a **Versão Leve** ocupa menos de meio megabyte e abre quase instantaneamente.

## Requisitos e instalação

- **Sistema operacional:** Windows 10 ou Windows 11 (64 bits).
- **Instalação:** não há instalador. Basta copiar o arquivo `RenamerStudio.exe` (da versão Leve ou Independente) para qualquer pasta ou pendrive e dar dois cliques para abrir.
- **Preferências e histórico:** o programa guarda automaticamente o tema escolhido, as pastas recentes e o histórico de renomeações em `%LocalAppData%\RenamerStudio`.

> **Aviso do Windows SmartScreen na primeira execução:** como o executável não possui assinatura digital comercial, o Windows pode exibir *"O Windows protegeu o computador"*. Clique em **Mais informações → Executar assim mesmo**.

## Visão geral da janela

A janela principal reúne controles de pasta no topo, o estúdio de regras à esquerda, a tabela de prévia e a régua interativa à direita, e a barra de segurança e execução no rodapé.

![Visão geral da janela principal com as 10 áreas numeradas](imagens/01_visao_geral.png)

| Nº | Área | Para que serve |
|---|---|---|
| 1 | **Pasta, Filtro e Escopo** | Escolhe ou digita a pasta (com histórico de recentes), abre no Explorer, filtra arquivos (`*.mp4`, `*.jpg;*.png`) e ativa **Subpastas** ou **Pastas**. |
| 2 | **Barra de Utilitários** | Acessa o **Histórico...** persistente, **Exportar CSV**, alterna **Modo Escuro / Claro** e abre a janela **Sobre**. |
| 3 | **Abas das 9 Regras** | Seleciona o tipo de regra a configurar e preencher antes de adicionar à lista. |
| 4 | **Lista de Regras** | Mostra as regras aplicadas de cima para baixo, com checkbox individual para ativar/desativar e **duplo clique para editar**. |
| 5 | **Organizar e Presets** | Botões **▲ Subir**, **▼ Descer**, **Remover**, **Limpar**, **Salvar regras...** e **Carregar regras...**. |
| 6 | **Proteção da Extensão** | Quando marcada (padrão), protege `.pdf`, `.jpg`, `.mp4` etc. contra alterações acidentais. |
| 7 | **Tabela e Prévia (Diff)** | Exibe nome original, novo nome com destaque colorido das mudanças, data de modificação, data EXIF e tamanho. |
| 8 | **Seleção, Ordem e Limpeza** | **Marcar / Desmarcar todos**, botões **▲ / ▼** para reordenação manual e **Limpar lista** (esvazia a tabela sem apagar arquivos do disco). |
| 9 | **Régua Interativa** | Numera cada caractere (do início e do fim), alterna entre nome original e transformado, e aceita clique/arraste. |
| 10 | **Desfazer e Renomear** | Reverte o último lote (mesmo após reiniciar) ou executa a renomeação após confirmação. |

## Tema claro e tema escuro

Clique em **Modo Escuro** (ou **Modo Claro**) no canto superior direito para alternar toda a interface instantaneamente. A escolha é salva automaticamente para as próximas execuções, preservando legibilidade máxima nas cores do *diff*, nos alertas em vermelho e na régua de posições.

![Renamer-Studio no Modo Escuro com prévia diff e régua exibindo o resultado após todas as regras](imagens/02_tema_escuro.png)

## Primeiros passos e conceitos fundamentais

1. Clique em **Escolher pasta...** ou **arraste uma pasta, várias pastas ou arquivos avulsos** diretamente para qualquer área da janela:
   - ao arrastar **várias pastas** com a opção **Pastas** desmarcada (padrão), o programa carrega automaticamente os **arquivos de dentro** de cada pasta arrastada e exibe a coluna **Subpasta**;
   - se a opção **Pastas** estiver marcada, arrastar várias pastas lista **as próprias pastas** para renomear seus nomes.
2. Se desejar, informe um **Filtro** (como `*.pdf`, `*.jpg;*.png` ou `Aula*`) e pressione **Enter** ou clique em **Recarregar**. Use `*` para listar tudo. Para começar de novo em outra pasta mantendo suas regras, clique em **Limpar lista**.
3. Escolha uma aba de regra, configure os campos e clique em **Adicionar regra**. Repita para combinar quantas regras precisar.
4. Confira a coluna **Novo nome (prévia)**:
   - **verde com destaque:** o item será renomeado, destacando exatamente os trechos inseridos ou alterados;
   - **cinza:** o nome não sofre alteração;
   - **âmbar (aviso):** o caminho está próximo do limite de 260 caracteres do Windows (passe o mouse para ver);
   - **vermelho (erro):** há conflito ou nome inválido; a renomeação fica bloqueada até a correção.
5. Clique em **Renomear** e confirme.

### Quatro conceitos essenciais

- **Posições começam em 1:** em `ABCDEF`, o `A` é o 1º caractere e o `F` é o 6º. Espaços também contam como caracteres.
- **Contagem a partir do fim:** disponível nas abas *Por posição*, *Inserir*, *Espaços*, *Numeração* e *Datas / EXIF*. Com ela marcada, a posição `1` é o **último** caractere — ideal para remover ou alterar sufixos de nomes com tamanhos diferentes (ex.: `_2023` no final).
- **Extensão protegida por padrão:** com *Não alterar a extensão* marcado, as regras e posições atuam apenas sobre o nome base (em `Relatorio.pdf`, do `R` ao `o`). Apenas a aba dedicada **Extensão** pode ajustar a extensão de forma controlada.
- **Execução em cascata:** cada regra atua sobre o resultado produzido pela regra anterior.

## Regra por posição

Substitui ou remove os caracteres compreendidos entre duas posições (ambas incluídas). Deixe **Substituir por** vazio para apenas apagar o trecho.

![Aba Por posição: substituindo o ano 2023 (posições 5 a 8) por 2024](imagens/03_por_posicao.png)

| Antes | Regra configurada | Depois |
|---|---|---|
| `REL_2023_Janeiro.pdf` | do 5º ao 8º → `2024` | `REL_2024_Janeiro.pdf` |
| `ABCDEF.txt` | do 2º ao 3º → *(vazio)* | `ADEF.txt` |
| `ABCDEFGH.pdf` | do 5º ao 6º → `XX` | `ABCDXXGH.pdf` |
| `Ata_Assembleia_2023.pdf` | do 1º ao 5º, *contando do fim* → *(vazio)* | `Ata_Assembleia.pdf` |
| `Contrato_2023.pdf` | do 1º ao 5º, *contando do fim* → *(vazio)* | `Contrato.pdf` |

> Se um arquivo tiver nome mais curto que as posições indicadas, a regra altera somente o trecho existente; se não existir nenhum caractere na faixa, o nome permanece intacto.

## Regra trocar texto e expressões regulares

Localiza todas as ocorrências de um trecho no nome e substitui por outro texto (ou apaga, se **Trocar por** ficar vazio).

- **Diferenciar maiúsculas/minúsculas:** desmarcado por padrão (`CAS`, `cas` e `Cas` combinam igualmente).
- **Usar Regex:** ativa Expressões Regulares do .NET, permitindo padrões avançados e grupos de captura (`$1`, `$2`, `$3`). A sintaxe é validada em tempo real enquanto você digita.

![Aba Trocar texto com Regex ativo reformatando datas AAAAMMDD para AAAA-MM-DD](imagens/04_trocar_texto_regex.png)

| Antes | Regra configurada | Depois |
|---|---|---|
| `CAS_Projeto_01.dwg` | `CAS` → `KAZ` | `KAZ_Projeto_01.dwg` |
| `cas_CAS_01.jpg` | `CAS` → `KAZ` (diferenciando caixa) | `cas_KAZ_01.jpg` |
| `IMG_20260315_001.jpg` | Regex `_(\d{4})(\d{2})(\d{2})_` → `_$1-$2-$3_` | `IMG_2026-03-15_001.jpg` |
| `Aula 01 (rascunho).mp4` | Regex `\s*\([^)]+\)` → *(vazio)* | `Aula 01.mp4` |

## Regra inserir

Acrescenta um texto fixo **no início**, **no fim**, **após o caractere nº** (onde `0` equivale ao início) ou **antes dos últimos** *N* caracteres (quando *Contar posições a partir do fim* está marcado).

![Aba Inserir adicionando o prefixo Viagem2026_ no início de fotos](imagens/05_inserir.png)

| Antes | Regra configurada | Depois |
|---|---|---|
| `Praia.jpg` | `Viagem2026_` no início | `Viagem2026_Praia.jpg` |
| `Contrato.pdf` | `_assinado` no fim | `Contrato_assinado.pdf` |
| `foto.jpg` | `-` após o 2º caractere | `fo-to.jpg` |
| `Relatorio2024.pdf` | `_` antes dos últimos 4 *(do fim)* | `Relatorio_2024.pdf` |

## Regras de espaços

Reúne quatro operações dedicadas a espaços. Ao clicar em qualquer campo numérico ou de texto, a opção correspondente é selecionada automaticamente.

![Aba Espaços trocando espaços por sublinhado, com espaços em destaque amarelo na régua](imagens/06_espacos.png)

1. **Remover todos os espaços:** elimina todos os espaços do nome.
2. **Substituir espaços por:** troca cada espaço pelo caractere escolhido (padrão `_`).
3. **Inserir espaço após o nº / antes dos últimos:** insere um espaço no ponto indicado.
4. **Remover espaço na posição:** apaga o caractere daquela posição **somente se ele for um espaço**, evitando remover letras por engano.

| Antes | Opção | Depois |
|---|---|---|
| `Meu Documento Final.docx` | Remover todos | `MeuDocumentoFinal.docx` |
| `Ata da Reunião 2026.pdf` | Substituir por `_` | `Ata_da_Reunião_2026.pdf` |
| `ABCDEF.txt` | Inserir após o 3º | `ABC DEF.txt` |
| `ABC DEF.txt` | Remover na posição 4 | `ABCDEF.txt` |
| `ABC DEF.txt` | Remover na posição 2 (`B` não é espaço) | `ABC DEF.txt` *(inalterado)* |

## Regra de numeração

Insere números sequenciais seguindo **exatamente a ordem exibida na tabela**. Arquivos desmarcados na coluna **Incluir** não recebem número e não consomem posições da sequência.

- **Começar / Passo / Dígitos:** controla o valor inicial, o incremento e o preenchimento com zeros à esquerda (`3` dígitos transforma `7` em `007`).
- **Antes / Depois:** textos que acompanham o número (ex.: `Aula_` antes e ` - ` depois), com **exemplo ao vivo**.
- **Reiniciar numeração em cada pasta *(marcado por padrão)*:** quando você trabalha com várias pastas ou subpastas ao mesmo tempo, a contagem recomeça automaticamente do valor definido em **Começar** (ex.: `00`, `01`, `02`…) em cada pasta. Desmarque a opção caso prefira uma numeração contínua única entre todas as pastas.
- **Controle da ordem:** os arquivos já são carregados em **ordem numérica natural** (estilo Windows Explorer: `cap1`, `cap2`, …, `cap9`, `cap10`, `cap20`). Clique no cabeçalho de **Nome original**, **Modificado em**, **EXIF** ou **Tamanho** para ordenar — ou use os botões **▲ / ▼** acima da tabela para ajustar manualmente a posição de qualquer item.

![Aba Numeração numerando videoaulas em ordem cronológica de gravação](imagens/07_numeracao.png)

| Antes (ordenado por data) | Configuração | Depois |
|---|---|---|
| `Introducao.mp4` (02/03) | Antes `Aula_`, 2 dígitos, depois ` - `, início | `Aula_01 - Introducao.mp4` |
| `Conceitos.mp4` (09/03) | *(mesma regra)* | `Aula_02 - Conceitos.mp4` |
| `Pratica.mp4` (16/03) | *(mesma regra)* | `Aula_03 - Pratica.mp4` |
| `Revisao.mp4` (23/03) | *(mesma regra)* | `Aula_04 - Revisao.mp4` |

## Regra maiúsculas e minúsculas

Padroniza a capitalização respeitando corretamente letras acentuadas da língua portuguesa (`pt-BR`). O destaque é o modo **Título Inteligente PT-BR**, que capitaliza cada palavra mas mantém preposições e artigos (*de, da, do, das, dos, e, em, para, com, por*…) em minúsculas (exceto quando abrem o nome).

![Aba Maiúsculas aplicando Título Inteligente PT-BR em documentos](imagens/08_maiusculas.png)

| Antes | Modo escolhido | Depois |
|---|---|---|
| `ata da reunião de março e abril.pdf` | Título Inteligente PT-BR | `Ata da Reunião de Março e Abril.pdf` |
| `de volta para o futuro.pdf` | Título Inteligente PT-BR | `De Volta para o Futuro.pdf` |
| `relatório de vendas.docx` | Capitalizar Todas As Palavras | `Relatório De Vendas.docx` |
| `MANUAL DO USUÁRIO.pdf` | Primeira letra (estilo frase) | `Manual do usuário.pdf` |
| `ata da reunião.pdf` | TUDO EM MAIÚSCULAS | `ATA DA REUNIÃO.pdf` |

## Regra de limpeza

Permite marcar uma ou várias higienizações numa única regra — ideal para padronizar arquivos baixados da internet ou enviados por terceiros:

- **Remover acentos e cedilha:** converte `ç`, `ã`, `é`, `ó` em caracteres ASCII limpos (`Reunião` → `Reuniao`).
- **Limpar sufixos de cópia:** remove automaticamente ` - Cópia`, ` - Cópia (2)`, ` - Copy`, ` (1)`, ` (2)` no fim do nome.
- **Reduzir espaços repetidos:** colapsa sequências de múltiplos espaços em um único espaço.
- **Reduzir separadores repetidos:** transforma `__` em `_` e `--` em `-`.
- **Remover espaços nas pontas (trim):** elimina espaços acidentais no início e no fim do nome.

![Aba Limpeza higienizando acentos, sufixos de cópia e separadores duplicados](imagens/09_limpeza.png)

| Antes | Opções ativas | Depois |
|---|---|---|
| `Relatório__final   de  Ação - Cópia (2).pdf` | Todas as 5 opções | `Relatorio_final de Acao.pdf` |
| `Apresentação__V2 - Copy.pptx` | Todas as 5 opções | `Apresentacao_V2.pptx` |
| `Orçamento   2026 (1).xlsx` | Todas as 5 opções | `Orcamento 2026.xlsx` |

## Regra datas e metadados EXIF

Insere datas dinâmicas extraídas de cada arquivo, no formato que você preferir (`yyyy-MM-dd`, `yyyyMMdd`, `dd-MM-yyyy`, `yyyy-MM-dd_HH-mm` ou formato livre).

- **Origens disponíveis:** *Modificado em*, *Criado em*, **EXIF (foto)** e *Data atual*.
- **Leitura EXIF nativa:** lê diretamente o cabeçalho *DateTimeOriginal* de fotografias **JPEG e TIFF** sem decodificar a imagem inteira. A data real da captura aparece também na coluna **EXIF** da tabela, permitindo ordenar fotos pela data em que foram tiradas mesmo depois de copiadas entre computadores.
- **Fallback configurável:** quando a origem é *EXIF (foto)*, você decide se arquivos sem metadados EXIF devem usar a data de modificação ou permanecer inalterados.

![Aba Datas / EXIF inserindo a data real de captura EXIF no início de fotos JPEG](imagens/10_datas_exif.png)

| Antes | Modificado em | Data EXIF | Depois (`yyyy-MM-dd_` no início) |
|---|---|---|---|
| `DSC_0142.jpg` | 20/11/2026 | 14/07/2025 16:35 | `2025-07-14_DSC_0142.jpg` |
| `DSC_0143.jpg` | 20/11/2026 | 15/07/2025 09:12 | `2025-07-15_DSC_0143.jpg` |
| `DSC_0144.jpg` | 20/11/2026 | 18/07/2025 18:45 | `2025-07-18_DSC_0144.jpg` |

## Regra de extensão

Permite padronizar ou substituir extensões **sem precisar desmarcar** *Não alterar a extensão* para o restante do lote. Assim, suas demais regras continuam protegendo o sufixo dos arquivos enquanto a aba **Extensão** atua de forma cirúrgica somente na extensão.

![Aba Extensão convertendo .JPEG em .jpg e normalizando extensões para minúsculas](imagens/11_extensao.png)

| Antes | Regras de extensão | Depois |
|---|---|---|
| `Foto_01.JPG` | Minúsculas | `Foto_01.jpg` |
| `Foto_02.JPEG` | Trocar `.jpeg` → `.jpg` + Minúsculas | `Foto_02.jpg` |
| `Resumo.pdf` | Trocar `.jpeg` → `.jpg` + Minúsculas | `Resumo.pdf` *(inalterado)* |

## Régua interativa de posições

Logo abaixo da tabela, a **régua interativa** exibe cada caractere do arquivo selecionado com duas numerações simultâneas — **início** (cinza) e **do fim** (azul) — e destaca espaços como um ponto (`·`) em fundo amarelo suave.

![Régua interativa destacando espaços, dupla numeração e seleção direta de caracteres](imagens/12_regua_interativa.png)

### Novidades da régua na versão 2.0

- **Três modos de visualização** (seletor **Exibir** no canto direito):
  1. **Nome original:** mostra o nome antes de qualquer regra.
  2. **Após todas as regras:** mostra o nome já transformado — essencial quando você encadeia várias regras que mudam o tamanho do nome.
  3. **Até a regra selecionada:** mostra exatamente o estado intermediário após a regra destacada na lista.
- **Seleção visual por clique e arraste:** clique e arraste sobre os caracteres desejados na régua para preencher automaticamente os campos numéricos da aba ativa (*Por posição*, *Inserir*, *Espaços*, *Numeração* ou *Datas / EXIF*), respeitando inclusive a opção *Contar posições a partir do fim*.

## Combinando editando e salvando regras

As regras são executadas em sequência de cima para baixo. No exemplo abaixo, três regras transformam `cas aula introducao.mp4` em `KAZ_Aula03_introducao.mp4`:

1. **Trocar texto:** `cas aula` → `KAZ` *(resultado: `KAZ introducao`)*
2. **Espaços:** substituir espaços por `_` *(resultado: `KAZ_introducao`)*
3. **Numeração:** `Aula` + 2 dígitos + `_` após o 4º caractere *(resultado: `KAZ_Aula03_introducao`)*

![Modo edição por duplo clique com barra de aviso âmbar e checkboxes individuais por regra](imagens/13_regras_combinadas_edicao.png)

### Recursos de produtividade na lista de regras

- **Editar com duplo clique:** dê um duplo clique em qualquer regra da lista para carregá-la de volta no editor em *modo edição* (banner âmbar no topo). Ajuste os valores e clique em **Salvar alteração da regra** — a regra permanece exatamente na sua posição original.
- **Ativar / desativar temporariamente:** desmarque a caixinha à esquerda de uma regra para testar o efeito sem apagá-la (ela aparece riscada na lista).
- **Reordenar:** use **▲ Subir** e **▼ Descer**; a prévia e a régua são recalculadas na hora.
- **Salvar e carregar conjuntos (`.regras`):** salve fluxos recorrentes na pasta `Conjuntos de regras`. Ao carregar quando já há regras na lista, o programa pergunta se deseja **substituir (Sim)**, **acrescentar no final (Não)** ou **cancelar**. Arquivos XML criados na v1.2 são importados automaticamente.

## Segurança conflitos histórico persistente e CSV

O Renamer-Studio incorpora múltiplas camadas de proteção contra perda de dados:

### Bloqueio automático de conflitos e nomes inválidos

Sempre que um novo nome apresentar qualquer irregularidade, a linha inteira fica destacada em **vermelho**, a barra inferior informa quantos problemas existem e o botão **Renomear** é desabilitado. Passe o mouse sobre a linha para ler o motivo exato.

![Detecção de conflito em vermelho bloqueando a renomeação quando dois arquivos teriam o mesmo nome](imagens/14_conflito_seguranca.png)

São bloqueados automaticamente:

- **nomes repetidos** entre itens da lista (comparação sem diferenciar caixa, como no Windows);
- **colisões com arquivos fora do filtro** já existentes na mesma pasta;
- **nomes vazios** ou compostos apenas por espaços;
- **nomes terminados em espaço ou ponto**;
- **caracteres proibidos pelo Windows:** `\ / : * ? " < > |`;
- **nomes reservados do sistema:** `CON`, `PRN`, `AUX`, `NUL`, `COM1`–`COM9` e `LPT1`–`LPT9`;
- **caminhos acima de 260 caracteres** (além de exibir aviso em âmbar a partir de 240 caracteres).

### Renomeação em duas fases e rollback automático

Cada lote é renomeado em duas etapas (`Original → Temporário único → Final`). Isso permite trocas cíclicas (`A ↔ B`) e mudanças apenas de maiúsculas/minúsculas (`relatorio.pdf` → `Relatorio.pdf`) sem falhas no NTFS. Se qualquer arquivo estiver aberto em outro programa ou sem permissão, **todas as alterações parciais são revertidas automaticamente**. Quando **Subpastas** e **Pastas** estão ativados, o motor renomeia primeiro os itens mais profundos antes das pastas pai.

### Histórico persistente e janela Histórico

Cada renomeação concluída é registrada em JSON (`%LocalAppData%\RenamerStudio\history`). O botão **Desfazer último** continua disponível mesmo depois de fechar e reabrir o programa. Clicando em **Histórico...** no topo, você visualiza todos os lotes anteriores, confere cada par *Nome anterior → Novo nome* e pode desfazer qualquer lote ativo com um clique.

![Janela de Histórico Persistente mostrando lotes registrados e detalhamento de cada arquivo](imagens/15_historico_persistente.png)

### Exportar relatório CSV

O botão **Exportar CSV** gera uma planilha com as colunas `Incluir`, `Tipo`, `Subpasta`, `Nome original`, `Novo nome`, `Status` e `Observacao` em **UTF-8 com BOM** e separador `;`, abrindo diretamente no Microsoft Excel com acentos perfeitos — útil para auditoria ou registro administrativo antes e depois de grandes lotes.

## Receitas prontas

| Objetivo | Como configurar no Renamer-Studio |
|---|---|
| Trocar uma sigla em todos os nomes | **Trocar texto:** `CAS` → `KAZ` |
| Converter datas `AAAAMMDD` em `AAAA-MM-DD` | **Trocar texto (Regex):** `(\d{4})(\d{2})(\d{2})` → `$1-$2-$3` |
| Apagar os 5 últimos caracteres (`_2023`) | **Por posição:** do 1º ao 5º, *contando do fim*, substituir por *(vazio)* |
| Inserir prefixo fixo | **Inserir:** `Projeto2026_` no início |
| Trocar espaços por sublinhado | **Espaços:** substituir por `_` |
| Numerar videoaulas pela data de gravação | Ordene por *Modificado em* → **Numeração:** antes `Aula_`, 2 dígitos, depois ` - `, início |
| Numerar slides numa ordem personalizada | Ajuste a lista com **▲ / ▼** → **Numeração:** 2 dígitos, depois `_`, início |
| Colocar nomes em formato de título brasileiro | **Maiúsculas:** *Título Inteligente PT-BR* |
| Tirar acentos e sufixos `" - Cópia"` / `"(1)"` | **Limpeza:** marcar *Remover acentos*, *Limpar sufixos de cópia* e *Espaços repetidos* |
| Prefixar fotos pela data real em que foram tiradas | **Datas / EXIF:** origem *EXIF (foto)*, formato `yyyy-MM-dd`, depois `_`, início |
| Padronizar `.JPEG` e `.JPG` para `.jpg` | **Extensão:** regra 1 trocar `.jpeg` → `.jpg`; regra 2 *minúsculas* |
| Numerar arquivos de várias pastas recomeçando em cada pasta | Arraste as pastas → **Numeração:** mantenha *Reiniciar numeração em cada pasta* marcado (padrão) |
| Padronizar arquivos de várias pastas selecionadas | Deixe **Pastas** desmarcado e **arraste as pastas** desejadas direto para a janela |
| Padronizar arquivos em várias subpastas | Marque **Subpastas**, adicione as regras, confira a coluna *Subpasta* e renomeie |
| Renomear nomes das próprias pastas | Marque **Pastas** e abra a pasta pai ou **arraste as pastas** diretamente para a janela |
| Gerar registro "Antes → Depois" para o Excel | Clique em **Exportar CSV** antes de clicar em **Renomear** |
| Desfazer uma renomeação feita ontem | Clique em **Histórico...**, selecione o lote e clique em **Desfazer lote selecionado** |

## Perguntas frequentes e solução de problemas

**Qual versão do `RenamerStudio.exe` devo baixar?**  
Se o computador já possui o .NET 9 Desktop Runtime, a **Versão Leve (~401 KB)** é a mais compacta. Para usar em qualquer Windows 10/11 sem instalar nada (ou levar em pendrive), use a **Versão Independente (~60 MB)**.

**Posso reutilizar os arquivos `.regras` da versão 1.2?**  
Sim. Clique em **Carregar regras...** e selecione o arquivo `.regras` XML antigo; o Renamer-Studio detecta o formato automaticamente e converte as regras.

**A coluna EXIF aparece com `—` em alguns arquivos.**  
Somente fotografias JPEG/TIFF gravadas por câmeras ou celulares costumam conter a tag EXIF *DateTimeOriginal*. Imagens recebidas por mensageiros (como WhatsApp) frequentemente têm o EXIF removido; nesses casos, marque *"Se não houver EXIF na foto, usar data de modificação"*.

**Apareceu "Erro ao renomear" e nada mudou.**  
Algum arquivo estava aberto em outro aplicativo (Word, Adobe Reader, reprodutor de vídeo) ou sem permissão de gravação. O Renamer-Studio reverteu todas as alterações automaticamente. Feche o arquivo e tente novamente.

**Posso desfazer uma renomeação depois de fechar o programa?**  
Sim. Diferentemente da v1.2, o Renamer-Studio v2.0 salva um histórico persistente em disco. Basta abrir o programa novamente e usar **Desfazer último** ou **Histórico...**.

**Se eu arrastar várias pastas para a janela, os arquivos de dentro delas são renomeados?**  
Sim! Com a opção **Pastas** desmarcada (padrão), o Renamer-Studio varre automaticamente os arquivos internos de cada pasta arrastada (respeitando o *Filtro* e *Subpastas*) e exibe a coluna **Subpasta** indicando a pasta de origem. Se quiser renomear os nomes das próprias pastas, basta marcar **Pastas**.

**Por que um arquivo não aparece na lista?**  
Verifique o campo **Filtro** (use `*` para mostrar todos os tipos) e lembre-se de que arquivos ocultos ou de sistema do Windows não são listados por segurança.

## Direitos autorais

**Renamer-Studio**, versão 2.0  
Autor: **Prof. Dr Márcio Andrei Guimarães**

Copyright © 2026 **Prof. Dr Márcio Andrei Guimarães**. Todos os direitos reservados.

Este software e este manual são protegidos pela Lei nº 9.610/1998 (Lei de Direitos Autorais) e pela Lei nº 9.609/1998 (Lei do Software) da República Federativa do Brasil. Nenhuma parte do software ou de sua documentação pode ser copiada, modificada, distribuída ou comercializada sem autorização prévia e por escrito do autor. Consulte o arquivo `LICENSE` na raiz do repositório.
