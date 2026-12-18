# Histórico de Desenvolvimento: Renomeador de Arquivos em Lote

**Autor do projeto:** Prof. Dr Márcio Andrei Guimarães
**Desenvolvimento assistido por:** Claude (Anthropic), no aplicativo Claude Code para desktop
**Período:** 24/11/2026 a 18/12/2026
**Versão atual do programa:** 1.2
**Repositório:** https://github.com/marcioandrei/RenomeadorLote (privado)

Este documento registra, em ordem cronológica, todas as etapas da criação do
Renomeador de Arquivos em Lote. Para cada etapa há:

- a **solicitação** do autor, transcrita como foi escrita;
- a **solução** proposta e implementada, com as decisões técnicas e o motivo de cada uma;
- os **testes** feitos e os **problemas** encontrados no caminho, com a correção aplicada.

---

## Sumário

- [Visão geral da evolução](#visão-geral-da-evolução)
- [Etapa 1 Pedido inicial e primeira versão em PowerShell](#etapa-1-pedido-inicial-e-primeira-versão-em-powershell)
- [Etapa 2 Mudança para uma pasta permanente](#etapa-2-mudança-para-uma-pasta-permanente)
- [Etapa 3 Geração do executável](#etapa-3-geração-do-executável)
- [Etapa 4 Pausa para testes](#etapa-4-pausa-para-testes)
- [Etapa 5 Aba de espaços versão 1.1](#etapa-5-aba-de-espaços-versão-11)
- [Etapa 6 Nome do autor no título da janela](#etapa-6-nome-do-autor-no-título-da-janela)
- [Etapa 7 Sugestões de melhorias](#etapa-7-sugestões-de-melhorias)
- [Etapa 8 As quatro melhorias versão 1.2](#etapa-8-as-quatro-melhorias-versão-12)
- [Etapa 9 Direitos autorais e repositório git](#etapa-9-direitos-autorais-e-repositório-git)
- [Etapa 10 Envio para o GitHub](#etapa-10-envio-para-o-github)
- [Etapa 11 Manual de uso em Markdown e PDF](#etapa-11-manual-de-uso-em-markdown-e-pdf)
- [Etapa 12 Envio do manual para o GitHub](#etapa-12-envio-do-manual-para-o-github)
- [Etapa 13 Este documento](#etapa-13-este-documento)
- [Problemas encontrados e como foram resolvidos](#problemas-encontrados-e-como-foram-resolvidos)
- [Decisões técnicas](#decisões-técnicas)
- [Estrutura atual do projeto](#estrutura-atual-do-projeto)

---

## Visão geral da evolução

| Etapa | Data | O que foi feito | Resultado |
|-------|------|-----------------|-----------|
| 1 | 24/11 | Primeira versão, com interface gráfica em PowerShell | `RenomeadorLote.ps1` e `Abrir Renomeador.bat` |
| 2 | 24/11 | Sessão movida para uma pasta permanente | `Z:\SWClaude\RenomeadorLoteV1.0` |
| 3 | 24/11 | Programa reescrito em C# e compilado | `RenomeadorLote.exe` **v1.0** |
| 5 | 24/11 | Aba **Espaços** | **v1.1** |
| 6 | 24/11 | Nome do autor na barra de título | v1.1 |
| 7 | 29/11 | Lista de melhorias possíveis | Escolha de 4 prioridades |
| 8 | 29/11 | Numeração, contagem do fim, régua, salvar/carregar regras | **v1.2** |
| 9 | 29/11 | Direitos autorais, LICENSE, README, repositório git | commit `04b26c3` |
| 10 | 29/11 | Envio para o GitHub (repositório privado) | `origin/main` |
| 11 | 30/11 | Manual de uso em Markdown e PDF, com 10 imagens; correção da régua | `docs/` |
| 12 | 30/11 | Envio do manual e da correção | commits `0a4a662` e `5d3baa7` |
| 13 | 18/12 | Este histórico | `HISTORICO_DE_DESENVOLVIMENTO.md` |

---

## Etapa 1 Pedido inicial e primeira versão em PowerShell

### Solicitação

> É possível criar um renomeador de arquivos em lote no qual eu pudesse selecionar
> onde eu poderia remover e acrescentar caracteres. Por exemplo: 1. uma opção onde
> eu pudesse escolher do 5º ao 6º caractere e substituir por um texto da minha
> escolha: 2. uma opção na qual eu poderia trocar um trecho específico do nome do
> arquivo por outro, por exemplo, trocar CAS por KAZ, 3. Uma opção onde poderia
> inserir caracteres específicos no nome do arquivo, com as opções no começo, no
> fim, ou após uma posição específica. Seria um renomeador bem personalizável no
> qual eu poderia escolher o que alterar no nome original do arquivo. É factível
> isso?

### Análise

A pergunta era se o programa seria viável, mas o pedido descrevia com clareza
três funções. A resposta foi **sim**, e a primeira versão foi construída em
seguida. A plataforma escolhida foi o **PowerShell com Windows Forms**, porque:

- já vem em qualquer Windows, sem instalar nada;
- permite criar uma janela gráfica de verdade, com botões, abas e tabela;
- consegue renomear arquivos locais diretamente. Uma página web, por exemplo, não consegue fazer isso de forma confiável.

### Solução implementada

Arquivos criados:

- `RenomeadorLote.ps1`: o programa;
- `Abrir Renomeador.bat`: um atalho de dois cliques que abre o programa sem a janela de console e sem esbarrar na política de execução de scripts do Windows.

**Funções da primeira versão:**

1. **Por posição:** do caractere nº X ao nº Y, substitui pelo texto escolhido. Se o texto ficar vazio, apenas remove.
2. **Trocar texto:** troca um trecho por outro, como `CAS` → `KAZ`, com a opção de diferenciar maiúsculas e minúsculas.
3. **Inserir:** acrescenta texto no início, no fim ou após uma posição.

**Recursos que já vieram nessa versão:**

- **Regras combináveis:** as regras ficam numa lista, são aplicadas em ordem e cada uma atua sobre o resultado da anterior. A lista tem os botões Subir, Descer, Remover e Limpar.
- **Prévia ao vivo:** uma tabela com o nome original e o novo nome antes de qualquer alteração.
  - verde: será renomeado;
  - cinza: não muda;
  - vermelho: há um problema.
- **Detecção de problemas:** nomes repetidos (também em relação a arquivos fora do filtro), nomes vazios, nomes terminados em espaço ou ponto e caracteres proibidos (`\ / : * ? " < > |`). Enquanto houver um problema, o programa não renomeia.
- **Proteção da extensão:** por padrão, as regras não alteram o `.pdf`, `.jpg` etc.
- **Filtro de arquivos:** como `*.pdf` ou `*.jpg;*.png`, e uma coluna "Incluir" para deixar arquivos de fora.
- **Renomeação em duas fases:** cada arquivo passa por um nome temporário antes do nome final. Isso permite:
  - trocar nomes entre arquivos (A↔B);
  - mudar só maiúsculas e minúsculas;
  - **reverter tudo automaticamente** se algum arquivo falhar no meio.
- **Desfazer último:** volta a última renomeação.

### Detalhe técnico: acentos

O Windows PowerShell 5.1 lê scripts sem marcação de codificação (BOM) como
ANSI, o que estragaria os acentos da interface ("Início", "Espaços"…). Por isso,
o script foi gravado em **UTF-8 com BOM**.

### Testes e problemas

As regras foram testadas com exemplos. Por exemplo, `ABCDEFGH.pdf` com "do 5º ao
6º por XX" resultou em `ABCDXXGH.pdf`, e `cas_CAS_01.jpg` resultou em
`KAZ_KAZ_01.jpg`. Também foram testadas a troca entre dois nomes e a reversão
automática. Problemas encontrados:

- **Erro na criação da tabela:** `Columns.AddRange` não aceitava uma lista genérica do PowerShell. A lista precisou ser convertida para o tipo exato, `[DataGridViewColumn[]]`.
- No script de teste, uma função auxiliar chamada `R` colidiu com um apelido interno do PowerShell (`Invoke-History`). Ela foi renomeada, e o problema estava só no teste, não no programa.

---

## Etapa 2 Mudança para uma pasta permanente

Os arquivos tinham sido criados numa pasta temporária da sessão. O autor moveu a
sessão para **`Z:\SWClaude\RenomeadorLoteV1.0`**, e o aplicativo copiou para lá
os arquivos já criados.

---

## Etapa 3 Geração do executável

### Solicitação

> é possível gerar um executável?

### Análise

Havia dois caminhos:

| Opção | Vantagem | Desvantagem |
|-------|----------|-------------|
| Empacotar o script PowerShell num .exe (ferramentas como PS2EXE) | Aproveita o script | Exige baixar ferramentas de terceiros; antivírus costumam desconfiar desse tipo de .exe |
| **Reescrever em C# e compilar** | .exe nativo, pequeno, sem console e sem política de execução | Exige reescrever o código |

A escolha foi a **segunda**. O Windows já traz um compilador C# junto com o .NET
Framework 4 (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`), então
**não foi preciso baixar nada**.

### Solução implementada

- `src/RenomeadorLote.cs`: o programa reescrito em C#, com exatamente as mesmas funções.
  - Como esse compilador só aceita **C# 5**, o código não usa recursos mais novos da linguagem, como `$"..."` e `?.`.
- `build.bat`: compila o programa com o comando `csc /target:winexe /codepage:65001` e as bibliotecas Windows Forms, Drawing e Core.
- `RenomeadorLote.exe`: cerca de 23 KB, funciona em qualquer Windows 10 ou 11 e pode ser copiado sozinho para outra pasta ou pendrive.

### Testes e problemas

- Um programa de teste compilado junto com o código conferiu as regras, a troca entre nomes e a reversão em caso de erro. O .exe foi aberto para confirmar o título da janela.
- **Problema:** o comentário `rem` do `build.bat` tinha acentos, e o `cmd` exibia o erro "'em' não é reconhecido…" por causa da codificação. A correção foi tirar os acentos do comentário.
- **Aviso registrado:** como o .exe não tem assinatura digital, o Windows SmartScreen pode alertar na primeira execução. A orientação é clicar em *Mais informações → Executar assim mesmo*.

---

## Etapa 4 Pausa para testes

### Solicitação

> Vou fazer alguns testes e solicitar outras funcionalidades depois

### Resposta

A recomendação foi testar com **cópias** de arquivos numa pasta separada e
lembrar que o botão **Desfazer último** está disponível.

---

## Etapa 5 Aba de espaços versão 1.1

### Solicitação

> Gostaria de adicionar uma aba para espaços no qual poderia: 1. remover todos os
> espaços; 2. substituir espaço por caracter; 3. adicionar/remover espaço em
> posição específica.

### Solução implementada

Nova aba **Espaços**, com quatro opções (o item 3 foi dividido em dois):

| Opção | Exemplo |
|-------|---------|
| Remover todos os espaços | `Meu Arquivo 01.pdf` → `MeuArquivo01.pdf` |
| Substituir espaços por (padrão `_`) | `Meu Arquivo 01.pdf` → `Meu_Arquivo_01.pdf` |
| Inserir espaço após o nº (0 = no início) | `ABCDEF` → `ABC DEF` (após o 3º) |
| Remover espaço na posição | `ABC DEF` → `ABCDEF` (posição 4) |

**Decisões de projeto:**

- "Remover espaço na posição" só apaga o caractere **se ele for um espaço**. Assim, um número de posição errado não apaga uma letra por engano.
- Ao clicar num campo, a opção correspondente é marcada sozinha.
- "Substituir por" vazio não é aceito: o programa sugere usar "Remover todos".
- Um espaço que fique no fim do nome aparece em vermelho na prévia, porque o Windows não aceita esse nome.

**Ajuste de redação:** "Remover o espaço na posição 4º" virou "Remover o espaço da 4ª posição".

A versão passou a **1.1**. A versão antiga em PowerShell não recebeu a aba e
virou opcional.

---

## Etapa 6 Nome do autor no título da janela

### Solicitação

> ficou excelente. Agora gostaria de Personalizar um detalhe. Na janela do
> programa, ao lado do nome do programa, gostaria que aparecesse "Prof. Dr Márcio
> Andrei Guimarães". É possível?

### Solução implementada

A barra de título passou a mostrar:

**Renomeador de Arquivos em Lote — Prof. Dr Márcio Andrei Guimarães**

O texto foi mantido **exatamente como foi pedido**, com "Dr" sem ponto, e o autor
foi avisado de que bastaria pedir para incluir o ponto. O título foi conferido
com o programa aberto, com os acentos corretos.

---

## Etapa 7 Sugestões de melhorias

### Contexto

A sessão passou a trabalhar numa nova pasta, **`Z:\VibeCode\Claude\RenomeadorLote_V1.2`**.

### Solicitação

> O que poderia ser atualizado ou implementado nesse software?

### Achado importante

Ao examinar a nova pasta, ficou claro que o código dela era **anterior à Etapa 6**:
faltava o nome do autor no título. Isso foi informado ao autor, e o nome foi
recolocado na etapa seguinte.

### Sugestões apresentadas

As marcadas com ⭐ foram as recomendadas como prioridade.

**Novas regras de renomeação:**

- ⭐ numeração sequencial;
- ⭐ posições contadas a partir do fim;
- maiúsculas e minúsculas;
- remoção de acentos;
- inserção de data (de modificação ou EXIF das fotos);
- limpeza de " (1)" e "- Cópia";
- expressões regulares.

**Facilidade de uso:**

- ⭐ régua de posições;
- ⭐ salvar e carregar conjuntos de regras;
- editar uma regra com duplo clique;
- arrastar uma pasta para a janela;
- incluir subpastas;
- lembrar a última pasta.

**Segurança:** histórico permanente e exportação "antes → depois" em CSV.

**Acabamento:** ícone próprio, janela "Sobre" e metadados do autor no .exe.

---

## Etapa 8 As quatro melhorias versão 1.2

### Solicitação

> Fazer as 4 sugeridas

### 1. Numeração sequencial (nova aba "Numeração")

- **Campos:**
  - começar em;
  - passo;
  - dígitos (completados com zeros: 3 → `001`);
  - texto antes e texto depois;
  - posição: início, fim ou após o nº.
- **Exemplo ao vivo:** mostra o resultado enquanto você ajusta, como `001_, 002_, 003_...`.
- **Ordem:** a numeração segue a **ordem da lista**. Para dar controle sobre essa ordem:
  - as colunas podem ser ordenadas com um clique no título;
  - foi criada a coluna **"Modificado em"**, que permite numerar por data, útil para fotos e aulas;
  - a coluna "Novo nome" não é ordenável, porque mudaria a própria numeração.
- **Arquivos desmarcados** não recebem número e não "gastam" números da sequência.

### 2. Contar posições a partir do fim

- Uma caixa **"Contar posições a partir do fim do nome"** foi colocada nas abas Por posição, Inserir, Espaços e Numeração.
- Com ela marcada, a posição 1 é o último caractere. Isso resolve o caso de nomes com tamanhos diferentes. Exemplo: remover os 5 últimos caracteres (`_2023`) de qualquer nome.
- Para inserções, o texto da opção muda de "Após o nº" para **"Antes dos últimos"**. Assim "antes dos últimos 3" em `ABCDEF` resulta em `ABC-DEF`, sem ambiguidade.

### 3. Régua de posições

- Um painel desenhado sob medida, abaixo da lista, mostra cada caractere do arquivo selecionado com **duas numerações**: a contada do início (cinza) e a contada do fim (azul).
- Os espaços aparecem como "·" em fundo amarelo.
- Com a extensão protegida, a régua mostra só o nome, que é o mesmo trecho em que as regras atuam.
- Nomes longos ganham uma barra de rolagem horizontal.

### 4. Salvar e carregar conjuntos de regras

- Botões **Salvar regras...** e **Carregar regras...**.
- Os arquivos `.regras` são gravados em XML na pasta "Conjuntos de regras", ao lado do programa. Se ela não puder ser criada, o programa usa a pasta Documentos.
- A opção "Não alterar a extensão" também é salva.
- Ao carregar com regras já na lista, o programa pergunta: **Sim** substitui, **Não** acrescenta, **Cancelar** desiste.

### Outros ajustes

- O nome do autor voltou ao título da janela.
- A versão passou a **1.2**.
- O layout foi reorganizado: abas mais altas, lista de regras menor e régua abaixo da tabela.

### Testes

- Todas as regras novas foram testadas: `010_Aula.mp4` para o 10º arquivo, `Relatorio_2024` → `Relatorio_`, entre outros. As regras antigas continuaram iguais.
- Salvar e recarregar um conjunto devolveu as mesmas regras.
- O layout foi conferido por **imagens da janela** geradas automaticamente.

### Problema investigado: demora para abrir

O programa levava cerca de 6 segundos para abrir. A medição mostrou que:

- o atraso não vinha das funções novas: **só criar a primeira fonte** (`Segoe UI`) levava cerca de 5,5 s;
- qualquer fonte tinha o mesmo efeito, inclusive a padrão do sistema;
- a causa é a quantidade de **fontes instaladas no computador**: 953 no sistema e 558 no usuário, cerca de 1.500 no total. O Windows as lê no primeiro uso de uma fonte.

**Conclusão:** não é um defeito do programa. Num computador comum, a abertura
leva 1 segundo ou menos. A orientação foi remover as fontes que não são usadas,
se quiser abrir mais rápido.

---

## Etapa 9 Direitos autorais e repositório git

### Solicitação

> podemos colocar o meu nome das e direitos autorais no arquivo, criar um
> repositório git e depois mandar para o github?

### Decisões tomadas com o autor

O assistente fez quatro perguntas antes de começar. As respostas foram:

| Pergunta | Resposta |
|----------|----------|
| Tipo de direitos autorais | **Todos os direitos reservados** |
| Visibilidade no GitHub | **Privado** |
| Como criar o repositório, já que a ferramenta `gh` não estava instalada | **O autor cria no site e envia o endereço** |
| Incluir o .exe no repositório? | **Sim** |

### Solução implementada

- **Metadados do .exe** (visíveis em Propriedades → Detalhes):
  - Empresa: *Prof. Dr Márcio Andrei Guimarães*;
  - Direitos autorais: *Copyright © 2026 Márcio Andrei Guimarães. Todos os direitos reservados.*
- **Cabeçalho do código-fonte** com o autor e o copyright.
- **`LICENSE`:** aviso de "Todos os direitos reservados" que cita a Lei nº 9.610/1998 (Lei de Direitos Autorais) e a Lei nº 9.609/1998 (Lei do Software), com isenção de garantias. É um texto padrão, não um parecer jurídico.
- **`README.md`:** página de apresentação do projeto no GitHub.
- **`.gitignore`:** deixa de fora a pasta "Conjuntos de regras" e os arquivos `.regras` (dados pessoais de uso) e os temporários.
- **`.gitattributes`:** mantém o fim de linha do Windows nos `.bat` e `.cs` e marca o `.exe` como binário.
- **Repositório git** criado na branch `main`, com o primeiro commit `04b26c3`, *"Renomeador de Arquivos em Lote v1.2"*, feito em nome do autor.

### Problema

Na primeira tentativa de commit, a mensagem foi passada ao git de um jeito que o
PowerShell não aceita. A correção foi gravar a mensagem num arquivo e usar
`git commit -F`.

---

## Etapa 10 Envio para o GitHub

### Solicitações

> Vou criar e mando

> https://github.com/marcioandrei/RenomeadorLote.git

### Solução

1. `git remote add origin https://github.com/marcioandrei/RenomeadorLote.git`
2. `git push -u origin main`, que deu certo sem pedir login, porque o computador já tinha credenciais guardadas.
3. Conferência: o commit local e o do GitHub eram o mesmo (`04b26c3`).

Também foi mencionada a possibilidade de criar uma **Release v1.2** com o .exe
anexado. Ela ainda não foi feita.

---

## Etapa 11 Manual de uso em Markdown e PDF

### Solicitação

> Baseado em nossa conversa, elabore um manual de uso detalhado, com exemplos de
> uso das funcionalidades e, se possível, adicione imagens. Faça o manual em pdf e
> markdwon

### Como as imagens foram feitas

Em vez de montagens, foi criado um **programa auxiliar de captura** que:

1. cria pastas de demonstração com arquivos de exemplo realistas, como relatórios, projetos "CAS", fotos e videoaulas com datas diferentes;
2. abre a janela do Renomeador fora da área visível da tela;
3. preenche os campos e clica em "Adicionar regra", como um usuário faria;
4. salva uma imagem da janela.

Assim, **cada imagem mostra o programa real** produzindo o resultado descrito no
manual. Foram 10 imagens:

- uma visão geral com as **9 áreas numeradas** por marcadores vermelhos;
- uma imagem para cada aba;
- contagem a partir do fim, régua (recorte), conflito em vermelho e regras combinadas.

### Problemas descobertos pelas imagens

1. **Defeito real no programa:** depois de ordenar a lista, a régua podia mostrar o arquivo selecionado **antes**, e não o atual. O evento que atualizava a régua (`SelectionChanged`) disparava antes de a linha atual mudar. A correção foi usar `CurrentCellChanged`. O .exe foi gerado de novo.
2. **A seleção azul escondia as cores:** na imagem do conflito, a linha vermelha ficou coberta pelo destaque da seleção. A solução foi tirar o destaque nas capturas, mantendo a régua no arquivo certo.

### Conteúdo do manual (`docs/MANUAL.md`)

20 seções:

- introdução, requisitos e visão geral numerada;
- primeiros passos e conceitos;
- uma seção para cada função, com **campos, imagem e tabela "Antes → Regra → Depois"**;
- combinação de regras etapa por etapa, incluindo um aviso de por que a ordem importa;
- organização da lista e conjuntos de regras;
- seleção de arquivos e segurança;
- **11 receitas prontas**;
- perguntas frequentes e direitos autorais.

Todos os exemplos das tabelas foram conferidos com o resultado real do programa.

Os títulos das seções foram escritos **sem números nem pontuação**, para que os
links do sumário funcionem tanto no GitHub quanto no PDF.

### Geração do PDF

As ferramentas já instaladas foram aproveitadas:

1. **Pandoc** converte o Markdown em HTML, com imagens e estilo embutidos;
2. o **Microsoft Edge**, em modo invisível, imprime o HTML em PDF.

Arquivos de apoio:

- `docs/pdf/estilo.css`:
  - página A4;
  - rodapé com o título e "Página X de Y";
  - tabelas com cabeçalho azul;
  - avisos em destaque amarelo;
  - capa sem rodapé.
- `docs/pdf/capa.html`: capa com título, versão, imagem do programa, autor e copyright.
- `docs/gerar_pdf.ps1`: gera o PDF de novo com um comando, depois de editar o manual.

### Revisão visual e ajustes

Para revisar o PDF, as páginas foram transformadas em imagens com o leitor de PDF
do próprio Windows (`Windows.Data.Pdf`) e montadas numa folha de miniaturas:

| Tentativa | Páginas | Problema | Ajuste |
|-----------|---------|----------|--------|
| 1 | 25 | Várias páginas com só uma tabela ou um aviso, empurrados pelas imagens grandes | Imagens reduzidas para 78% da largura |
| 2 | 24 | Ainda havia sobras e um título solto antes de uma tabela | Imagens a 68%; parágrafos introdutórios presos à tabela ou lista seguinte |
| 3 | **22** | Resultado aprovado | — |

O README ganhou um link para o manual.

---

## Etapa 12 Envio do manual para o GitHub

### Solicitação

> Sim, enviar

### Solução

Dois commits separados, para o histórico ficar mais claro:

| Commit | Mensagem | Conteúdo |
|--------|----------|----------|
| `0a4a662` | Corrige a régua de posições após ordenar a lista | código-fonte e .exe |
| `5d3baa7` | Adiciona manual de uso em Markdown e PDF | `docs/` e README |

Depois do `git push`, foi conferido que o GitHub e o computador estavam na mesma
versão (`5d3baa7`).

---

## Etapa 13 Este documento

### Solicitação

> Faça um documento que mostre todas as etapas da elaboração do renomeador até
> aqui, indicando todas as solicitações e prompts e as soluções apontadas por
> você, com riqueza de detalhes. Grave este documento da pasta do projeto com .md.

### Solução

Este arquivo, `HISTORICO_DE_DESENVOLVIMENTO.md`, gravado na raiz do projeto.

---

## Problemas encontrados e como foram resolvidos

| # | Etapa | Problema | Causa | Solução |
|---|-------|----------|-------|---------|
| 1 | 1 | Acentos quebrados no PowerShell 5.1 | Script lido como ANSI | Gravar em UTF-8 com BOM |
| 2 | 1 | Erro ao criar as colunas da tabela | Tipo de lista incompatível | Converter para `[DataGridViewColumn[]]` |
| 3 | 3 | Erro "'em' não é reconhecido" no `build.bat` | Acentos no comentário `rem` | Comentário sem acentos |
| 4 | 3 | Aviso do SmartScreen | .exe sem assinatura digital | Orientação: *Mais informações → Executar assim mesmo* |
| 5 | 7 | Nome do autor ausente na pasta V1.2 | A pasta tinha uma cópia anterior à Etapa 6 | Nome recolocado na Etapa 8 |
| 6 | 8 | Abertura lenta (cerca de 6 s) | Cerca de 1.500 fontes instaladas no computador | Diagnóstico e orientação; não é defeito do programa |
| 7 | 9 | Commit com mensagem rejeitada | Sintaxe do PowerShell | Mensagem num arquivo, com `git commit -F` |
| 8 | 11 | Régua mostrando o arquivo errado depois de ordenar | Evento `SelectionChanged` antes da troca de linha | Uso de `CurrentCellChanged` |
| 9 | 11 | Linha vermelha escondida nas imagens | Destaque da seleção | Destaque removido nas capturas |
| 10 | 11 | Páginas quase vazias no PDF | Imagens grandes empurrando tabelas | Imagens menores e regras de quebra de página |

---

## Decisões técnicas

- **C# com .NET Framework 4 e o compilador do Windows:** o .exe é pequeno, não depende de instalação, não exige baixar ferramentas e funciona em qualquer Windows 10 ou 11.
- **Regras como uma lista ordenada:** cada regra é simples, mas a combinação delas cobre casos complexos. A régua e a prévia ajudam a entender o efeito de cada uma.
- **Segurança antes de tudo:**
  - prévia obrigatória;
  - bloqueio enquanto houver conflitos;
  - confirmação antes de renomear;
  - renomeação em duas fases com reversão automática;
  - botão de desfazer.
- **Extensão protegida por padrão:** evita, por exemplo, transformar `foto.jpg` em `foto.jpg_v2` por descuido.
- **Contagem a partir do fim como opção, não como aba separada:** a mesma lógica serve a quatro tipos de regra, e o texto das opções muda para não deixar dúvida.
- **Conjuntos de regras em XML:** formato legível, gravado com uma biblioteca que já vem no .NET e fácil de copiar entre computadores.
- **Imagens do manual geradas pelo próprio programa:** garante que o manual mostre o comportamento real. Foi esse processo que revelou o defeito da régua.
- **Repositório privado, com direitos reservados:** protege a autoria, com o .exe incluído para facilitar o download.

---

## Estrutura atual do projeto

```
RenomeadorLote_V1.2/
├── RenomeadorLote.exe              Programa pronto para usar (v1.2)
├── build.bat                       Recompila o .exe a partir do código
├── src/
│   └── RenomeadorLote.cs           Código-fonte (C# 5, cerca de 770 linhas)
├── docs/
│   ├── MANUAL.md                   Manual de uso (Markdown)
│   ├── Manual_RenomeadorLote.pdf   Manual de uso (PDF, 22 páginas)
│   ├── gerar_pdf.ps1               Gera o PDF de novo a partir do MANUAL.md
│   ├── imagens/                    10 capturas de tela usadas no manual
│   └── pdf/
│       ├── estilo.css              Aparência do PDF
│       └── capa.html               Capa do PDF
├── README.md                       Apresentação do projeto
├── LICENSE                         Todos os direitos reservados
├── HISTORICO_DE_DESENVOLVIMENTO.md Este documento
├── .gitignore
└── .gitattributes
```

**Histórico de commits:**

| Commit | Data | Mensagem |
|--------|------|----------|
| `04b26c3` | 29/11/2026 | Renomeador de Arquivos em Lote v1.2 |
| `0a4a662` | 30/11/2026 | Corrige a régua de posições após ordenar a lista |
| `5d3baa7` | 30/11/2026 | Adiciona manual de uso em Markdown e PDF |

---

Copyright © 2026 Márcio Andrei Guimarães. Todos os direitos reservados.
