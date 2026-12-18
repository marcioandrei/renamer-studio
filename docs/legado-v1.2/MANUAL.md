# Manual de Uso: Renomeador de Arquivos em Lote

**Versão 1.2**
Autor: Prof. Dr Márcio Andrei Guimarães
Copyright © 2026 Márcio Andrei Guimarães. Todos os direitos reservados.

---

## Sumário

- [Introdução](#introdução)
- [Requisitos e instalação](#requisitos-e-instalação)
- [Visão geral da janela](#visão-geral-da-janela)
- [Primeiros passos](#primeiros-passos)
- [Conceitos importantes](#conceitos-importantes)
- [Regra por posição](#regra-por-posição)
- [Regra trocar texto](#regra-trocar-texto)
- [Regra inserir](#regra-inserir)
- [Regras de espaços](#regras-de-espaços)
- [Regra de numeração](#regra-de-numeração)
- [Contar posições a partir do fim](#contar-posições-a-partir-do-fim)
- [Régua de posições](#régua-de-posições)
- [Combinando várias regras](#combinando-várias-regras)
- [Organizando a lista de regras](#organizando-a-lista-de-regras)
- [Salvando e carregando conjuntos de regras](#salvando-e-carregando-conjuntos-de-regras)
- [Escolhendo quais arquivos renomear](#escolhendo-quais-arquivos-renomear)
- [Segurança conflitos e desfazer](#segurança-conflitos-e-desfazer)
- [Receitas prontas](#receitas-prontas)
- [Perguntas frequentes e solução de problemas](#perguntas-frequentes-e-solução-de-problemas)
- [Direitos autorais](#direitos-autorais)

---

## Introdução

O **Renomeador de Arquivos em Lote** troca o nome de muitos arquivos de uma vez,
seguindo regras que você monta. Com ele você pode, por exemplo:

- trocar um trecho do nome por outro, como `CAS` por `KAZ`;
- substituir ou apagar caracteres de posições específicas, como do 5º ao 8º;
- acrescentar textos no início, no fim ou no meio do nome;
- remover ou substituir espaços;
- numerar arquivos em sequência (`Aula_01`, `Aula_02`…);
- combinar várias dessas regras e salvá-las para usar de novo.

O programa sempre mostra uma **prévia** do novo nome de cada arquivo. Nada é
alterado até você clicar em **Renomear**, e a última renomeação pode ser
desfeita.

## Requisitos e instalação

- **Sistema:** Windows 10 ou Windows 11.
- **Instalação:** não é preciso instalar nada. O programa é um único arquivo,
  `RenomeadorLote.exe`, que pode ser copiado para qualquer pasta ou pendrive.
- **Para abrir:** dê dois cliques em `RenomeadorLote.exe`.

> **Aviso do Windows na primeira execução:** como o programa não tem assinatura
> digital, o Windows pode exibir "O Windows protegeu o computador". Nesse caso,
> clique em **Mais informações → Executar assim mesmo**.

## Visão geral da janela

![Janela principal com as áreas numeradas](imagens/01_visao_geral.png)

| Nº | Área | Para que serve |
|----|------|----------------|
| 1 | **Pasta e Filtro** | Escolhe a pasta dos arquivos e quais tipos aparecem na lista (por exemplo, `*.pdf`). |
| 2 | **Abas de regras** | Cinco tipos de regra: Por posição, Trocar texto, Inserir, Espaços e Numeração. |
| 3 | **Lista de regras** | As regras que você adicionou, aplicadas de cima para baixo. |
| 4 | **Salvar / Carregar regras** | Guarda o conjunto de regras num arquivo para reutilizar depois. |
| 5 | **Não alterar a extensão** | Quando marcado (padrão), as regras não mexem no `.pdf`, `.jpg` etc. |
| 6 | **Lista de arquivos e prévia** | Mostra o nome original, o novo nome e a data de modificação de cada arquivo. |
| 7 | **Régua de posições** | Mostra o número de cada caractere do arquivo selecionado. |
| 8 | **Marcar / Desmarcar todos** | Inclui ou exclui todos os arquivos da renomeação de uma vez. |
| 9 | **Desfazer último / Renomear** | Executa a renomeação ou volta os nomes anteriores. |

## Primeiros passos

1. Clique em **Escolher pasta...** e selecione a pasta com os arquivos.
2. Se quiser, digite um **Filtro** e pressione Enter ou clique em **Recarregar**.
   Exemplos: `*.pdf` (só PDFs), `*.jpg;*.png` (JPG e PNG), `Aula*` (nomes que
   começam com "Aula"). Use `*` para mostrar todos os arquivos.
3. Escolha uma aba, preencha os campos e clique em **Adicionar regra**.
4. Confira a coluna **Novo nome (prévia)**:
   - **verde**: o arquivo será renomeado;
   - **cinza**: o nome não muda;
   - **vermelho**: há um problema a corrigir (veja [Segurança](#segurança-conflitos-e-desfazer)).
5. Clique em **Renomear** e confirme.

> **Dica:** antes de usar em arquivos importantes, faça um teste numa pasta com cópias.

## Conceitos importantes

**Posições começam em 1.** No nome `ABCDEF`, o `A` é o 1º caractere, o `B` o 2º,
e assim por diante. "Do 2º ao 3º caractere" corresponde a `BC`. Espaços também
contam como caracteres.

**A extensão fica protegida.** Com a opção *Não alterar a extensão* marcada, as
regras e as posições valem só para o nome, sem o `.pdf`, `.jpg` etc. Em
`Relatorio.pdf`, a 1ª posição é o `R` e a última é o `o`.

**As regras são aplicadas em ordem.** Cada regra atua sobre o resultado da
anterior. Por isso a ordem da lista faz diferença (veja
[Combinando várias regras](#combinando-várias-regras)).

**A prévia é atualizada na hora.** Qualquer mudança nas regras, na ordem ou nos
arquivos marcados aparece imediatamente na coluna de prévia.

## Regra por posição

Substitui ou apaga os caracteres que estão entre duas posições do nome.

**Campos:**

- **Do caractere nº / ao caractere nº:** o trecho a alterar. As duas posições estão incluídas.
- **Substituir por:** o novo texto. **Se ficar vazio, o trecho é apenas removido.**
- **Contar posições a partir do fim do nome:** veja [Contar posições a partir do fim](#contar-posições-a-partir-do-fim).

**Exemplo: trocar o ano 2023 por 2024 em relatórios.** No nome `REL_2023_Janeiro`,
o ano ocupa da 5ª à 8ª posição (`R`=1, `E`=2, `L`=3, `_`=4, `2`=5 … `3`=8).

![Aba Por posição: do 5º ao 8º caractere substituído por 2024](imagens/02_por_posicao.png)

| Antes | Regra | Depois |
|-------|-------|--------|
| `REL_2023_Janeiro.pdf` | do 5º ao 8º → `2024` | `REL_2024_Janeiro.pdf` |
| `REL_2023_Fevereiro.pdf` | do 5º ao 8º → `2024` | `REL_2024_Fevereiro.pdf` |
| `ABCDEF.txt` | do 2º ao 3º → *(vazio)* | `ADEF.txt` |
| `ABCDEFGH.pdf` | do 5º ao 6º → `XX` | `ABCDXXGH.pdf` |

> Se o nome for mais curto que as posições indicadas, a regra altera só o que
> existir. Se não existir nada, o nome fica como está.

## Regra trocar texto

Procura um trecho no nome e troca **todas** as ocorrências por outro texto.

**Campos:**

- **Procurar:** o trecho a ser encontrado.
- **Trocar por:** o novo texto. Se ficar vazio, o trecho é apagado.
- **Diferenciar maiúsculas/minúsculas:**
  - **desmarcado** (padrão): `CAS`, `cas` e `Cas` são tratados como iguais;
  - **marcado:** só troca o trecho escrito exatamente igual.

![Aba Trocar texto: CAS por KAZ](imagens/03_trocar_texto.png)

| Antes | Regra | Depois |
|-------|-------|--------|
| `CAS_Projeto_01.dwg` | `CAS` → `KAZ` | `KAZ_Projeto_01.dwg` |
| `Memorial_CAS.docx` | `CAS` → `KAZ` | `Memorial_KAZ.docx` |
| `cas_CAS_01.jpg` | `CAS` → `KAZ` (sem diferenciar) | `KAZ_KAZ_01.jpg` |
| `cas_CAS_01.jpg` | `CAS` → `KAZ` (diferenciando) | `cas_KAZ_01.jpg` |
| `Foto - Cópia.jpg` | ` - Cópia` → *(vazio)* | `Foto.jpg` |

## Regra inserir

Acrescenta um texto em um ponto do nome.

**Campos:**

- **Texto a inserir:** o texto a acrescentar.
- **No início / No fim / Após o caractere nº:** onde o texto entra.
  - Na opção "após o caractere nº", o valor 0 equivale a "no início".
- **Contar posições a partir do fim:** a opção "após o caractere nº" passa a ser
  **"Antes dos últimos"** nº caracteres.

![Aba Inserir: prefixo Viagem2026_ no início](imagens/04_inserir.png)

| Antes | Regra | Depois |
|-------|-------|--------|
| `Praia.jpg` | `Viagem2026_` no início | `Viagem2026_Praia.jpg` |
| `Contrato.pdf` | `_assinado` no fim | `Contrato_assinado.pdf` |
| `foto.jpg` | `-` após o 2º caractere | `fo-to.jpg` |
| `Relatorio2024.pdf` | `_` antes dos últimos 4 *(do fim)* | `Relatorio_2024.pdf` |

## Regras de espaços

A aba **Espaços** reúne quatro operações. Escolha uma opção e clique em
**Adicionar regra**. Ao clicar num campo, a opção dele é marcada sozinha.

![Aba Espaços: substituir espaços por sublinhado](imagens/05_espacos.png)

1. **Remover todos os espaços.**
2. **Substituir espaços por:** troca cada espaço pelo caractere ou texto
   indicado. O padrão é `_`.
3. **Inserir espaço após o nº:** com 0, o espaço entra no início. Com a contagem a
   partir do fim, a opção vira "antes dos últimos" nº caracteres, e 0 significa no fim.
4. **Remover espaço na posição:** apaga o caractere daquela posição **somente se
   for um espaço**. Se não for, o nome não muda, para nada ser apagado por engano.

| Antes | Opção | Depois |
|-------|-------|--------|
| `Meu Documento Final.docx` | Remover todos | `MeuDocumentoFinal.docx` |
| `Ata da Reunião.pdf` | Substituir por `_` | `Ata_da_Reunião.pdf` |
| `Lista de Presença.xlsx` | Substituir por `-` | `Lista-de-Presença.xlsx` |
| `ABCDEF.txt` | Inserir após o 3º | `ABC DEF.txt` |
| `ABC DEF.txt` | Remover na posição 4 | `ABCDEF.txt` |
| `ABC DEF.txt` | Remover na posição 2 (`B` não é espaço) | `ABC DEF.txt` *(sem mudança)* |

> **Dica:** use a [régua de posições](#régua-de-posições) para descobrir em que
> posição está o espaço. Na régua, os espaços aparecem como um ponto (·) em
> destaque amarelo.

## Regra de numeração

Acrescenta um número sequencial a cada arquivo: 1º arquivo, 2º arquivo e assim
por diante.

**Campos:**

- **Começar em:** o primeiro número (padrão 1).
- **Passo:** de quanto em quanto o número aumenta. Com 1, a sequência é 1, 2, 3; com 10, é 10, 20, 30.
- **Dígitos:** a quantidade mínima de dígitos, completada com zeros. Com 3, o número 7 vira `007`.
- **Texto antes / depois:** textos que acompanham o número, como `Aula_` antes e ` - ` depois.
- **Início / Fim / Após o nº:** onde o número entra. Funciona como na regra Inserir.
- **Ex.:** um exemplo ao vivo do resultado (`Aula_01 - , Aula_02 - , ...`).

**A ordem da numeração é a ordem da lista de arquivos.** Para mudar a ordem,
clique no título de uma coluna:

- **Nome original:** ordem alfabética;
- **Modificado em:** ordem por data (do mais antigo para o mais novo; clique de novo para inverter).

Arquivos **desmarcados** não recebem número e não "gastam" números da sequência.

**Exemplo: numerar videoaulas pela data de gravação.** A lista foi ordenada pela
coluna *Modificado em*.

![Aba Numeração: Aula_01 - , Aula_02 - … pela ordem de data](imagens/06_numeracao.png)

| Antes (por data) | Depois |
|------------------|--------|
| `Introducao.mp4` (02/03) | `Aula_01 - Introducao.mp4` |
| `Conceitos.mp4` (09/03) | `Aula_02 - Conceitos.mp4` |
| `Pratica.mp4` (16/03) | `Aula_03 - Pratica.mp4` |
| `Revisao.mp4` (23/03) | `Aula_04 - Revisao.mp4` |

**Outros exemplos:**

| Configuração | Resultado para o 1º, 2º e 3º arquivo |
|--------------|---------------------------------------|
| Começar 1, 3 dígitos, depois `_`, no início | `001_Foto`, `002_Foto`, `003_Foto` |
| Começar 10, passo 10, 2 dígitos, antes ` - `, no fim | `Foto - 10`, `Foto - 20`, `Foto - 30` |
| Começar 2024, 4 dígitos, antes `(`, depois `)`, no fim | `Ata(2024)`, `Ata(2025)`, `Ata(2026)` |

## Contar posições a partir do fim

As abas **Por posição**, **Inserir**, **Espaços** e **Numeração** têm a opção
**Contar posições a partir do fim do nome**. Ela resolve um problema comum:
alterar o final de nomes que têm **tamanhos diferentes**.

Com a opção marcada, o **último** caractere do nome é a posição 1, o penúltimo é
a 2, e assim por diante. Na régua de posições, essa contagem aparece na linha
azul **"do fim"**.

**Exemplo: remover o ano (`_2023`) do final de nomes de tamanhos variados.** Os
cinco últimos caracteres são `_2023`, então a regra é "do 1º ao 5º, contando do fim".

![Contando do fim: remover do 1º ao 5º caractere](imagens/07_contar_do_fim.png)

| Antes | Depois |
|-------|--------|
| `Ata_Assembleia_2023.pdf` | `Ata_Assembleia.pdf` |
| `Contrato_2023.pdf` | `Contrato.pdf` |
| `Relatorio_Vendas_2023.pdf` | `Relatorio_Vendas.pdf` |

Contar do início não funcionaria aqui, porque o `_2023` começa numa posição
diferente em cada nome.

**Como a opção muda cada aba:**

| Aba | Sem a opção | Com a opção |
|-----|-------------|-------------|
| Por posição | do Xº ao Yº a partir do começo | do Xº ao Yº a partir do fim (1 = último) |
| Inserir | após o nº | antes dos últimos nº caracteres |
| Espaços | inserir após o nº / remover na posição nº | inserir antes dos últimos nº / remover na posição nº a partir do fim |
| Numeração | após o nº | antes dos últimos nº caracteres |

## Régua de posições

Logo abaixo da lista de arquivos, a **régua** mostra o arquivo selecionado com
cada caractere numerado. Clique em qualquer arquivo da lista para vê-lo na régua.

![Régua de posições](imagens/08_regua.png)

- **Linha "início"** (cinza): a posição contada do começo do nome.
- **Linha "do fim"** (azul): a posição contada a partir do fim.
- **Espaços** aparecem como um **ponto (·)** sobre fundo amarelo.
- Com a extensão protegida, a régua mostra o nome **sem a extensão**, que é o mesmo trecho em que as regras atuam.
- A régua mostra o nome **original**. Se houver várias regras, lembre-se de que
  cada uma atua sobre o resultado da anterior.
- Para nomes longos, use a barra de rolagem horizontal da régua.

No exemplo acima, em `Ata da Reunião 2024`, o espaço antes do ano está na
**15ª posição** contando do início, ou na **5ª** contando do fim.

## Combinando várias regras

Você pode adicionar quantas regras quiser. Elas são aplicadas **em sequência**,
de cima para baixo.

**Exemplo: padronizar nomes de aulas.** Os arquivos originais são
`cas aula introducao.mp4`, `cas aula conceitos basicos.mp4` e
`cas aula exercicios.mp4`. As regras são:

1. **Trocar texto:** `cas aula` → `KAZ`
2. **Espaços:** substituir espaços por `_`
3. **Numeração:** texto antes `Aula`, depois `_`, 2 dígitos, após o 4º caractere

![Três regras combinadas](imagens/10_regras_combinadas.png)

Veja o que acontece com `cas aula introducao`, que é o 3º da lista em ordem alfabética:

| Etapa | Resultado |
|-------|-----------|
| Nome original | `cas aula introducao` |
| Após a regra 1 | `KAZ introducao` |
| Após a regra 2 | `KAZ_introducao` |
| Após a regra 3 | `KAZ_Aula03_introducao` |

> **A ordem importa.** Se a regra 2 (espaços) viesse antes da regra 1, o texto
> procurado `cas aula` não seria mais encontrado, porque já teria virado
> `cas_aula`.

## Organizando a lista de regras

Abaixo da lista de regras há quatro botões:

- **▲ Subir / ▼ Descer:** mudam a posição da regra selecionada.
- **Remover:** apaga a regra selecionada.
- **Limpar tudo:** apaga todas as regras.

Para **alterar** uma regra, remova-a e adicione-a de novo com os valores
corretos. Depois, use Subir ou Descer para colocá-la na posição certa.

## Salvando e carregando conjuntos de regras

Se você repete o mesmo tipo de renomeação com frequência, salve as regras.

**Para salvar:**

1. Monte as regras.
2. Clique em **Salvar regras...**.
3. Dê um nome ao conjunto, como "Padronizar aulas", e clique em **Salvar**.

O arquivo é gravado com a extensão `.regras`, na pasta **Conjuntos de regras**,
ao lado do programa. Junto com as regras, fica salva a opção *Não alterar a extensão*.

**Para carregar:**

1. Clique em **Carregar regras...** e escolha o arquivo `.regras`.
2. Se já houver regras na lista, o programa pergunta:
   - **Sim:** substitui as regras atuais pelas do arquivo;
   - **Não:** acrescenta as regras do arquivo no final da lista;
   - **Cancelar:** não faz nada.

> Os arquivos `.regras` podem ser copiados para outro computador ou enviados a
> colegas que também usem o programa.

## Escolhendo quais arquivos renomear

- **Filtro:** mostra só os arquivos que combinam com o padrão.
  - `*` vale para qualquer sequência de caracteres; `?` vale para um único caractere.
  - Separe vários padrões com ponto e vírgula: `*.jpg;*.png`.
  - Depois de mudar o filtro, pressione Enter ou clique em **Recarregar**.
- **Coluna Incluir:** desmarque um arquivo para deixá-lo de fora. Ele continua
  na lista, com o nome inalterado.
- **Marcar todos / Desmarcar todos:** alteram todos os arquivos de uma vez.
- **Ordenar:** clique no título *Nome original* ou *Modificado em*. A ordem afeta a numeração.
- **Recarregar:** lê a pasta de novo, útil se você mexeu nos arquivos por fora do programa.
- **Arquivos ocultos** do Windows não aparecem na lista e nunca são renomeados.

## Segurança conflitos e desfazer

O programa foi pensado para evitar erros e perda de arquivos.

**Conflitos e nomes inválidos.** Se um novo nome tiver algum problema, a célula
fica **vermelha** e a barra inferior informa quantos arquivos estão nessa
situação. Passe o mouse sobre a célula para ver o motivo. Enquanto houver
problemas, o botão **Renomear** não executa nada.

![Conflito: dois arquivos ficariam com o nome Foto1.jpg](imagens/09_conflito.png)

No exemplo, remover os espaços de `Foto 1.jpg` daria `Foto1.jpg`, mas esse nome
já existe na pasta. Para resolver, mude as regras ou desmarque o arquivo.

São considerados problemas:

- **nome repetido:** dois arquivos ficariam com o mesmo nome, inclusive com
  arquivos da pasta que não aparecem por causa do filtro;
- **nome vazio;**
- **nome terminado em espaço ou ponto;**
- **caracteres proibidos pelo Windows:** `\ / : * ? " < > |`.

**Confirmação.** Antes de renomear, o programa pergunta quantos arquivos serão
alterados.

**Reversão automática.** A renomeação é feita em duas etapas. Se ocorrer um erro
no meio, por exemplo com um arquivo aberto em outro programa, **todas** as
alterações são desfeitas e os arquivos voltam aos nomes originais.

**Desfazer último.** Depois de renomear, o botão **Desfazer último** devolve os
nomes anteriores. Ele desfaz **apenas a última** renomeação e só funciona
enquanto o programa estiver aberto.

**Trocas e maiúsculas.** O programa consegue trocar nomes entre dois arquivos
(`A` vira `B` e `B` vira `A`) e mudar só maiúsculas e minúsculas
(`relatorio` → `Relatorio`), coisas que o Windows normalmente não faz direto.

## Receitas prontas

| Objetivo | Como fazer |
|----------|------------|
| Trocar uma sigla em todos os nomes | **Trocar texto:** `CAS` → `KAZ` |
| Apagar " - Cópia" dos nomes | **Trocar texto:** ` - Cópia` → *(vazio)* |
| Apagar os 4 primeiros caracteres | **Por posição:** do 1º ao 4º, substituir por *(vazio)* |
| Apagar os 4 últimos caracteres | **Por posição:** do 1º ao 4º, *contando do fim*, *(vazio)* |
| Pôr a data no início | **Inserir:** `2026-11-30_` no início |
| Pôr "_final" no fim | **Inserir:** `_final` no fim |
| Trocar espaços por sublinhado | **Espaços:** substituir por `_` |
| Tirar todos os espaços | **Espaços:** remover todos |
| Numerar fotos por data | Ordene por *Modificado em* → **Numeração:** 3 dígitos, depois `_`, no início |
| Numerar aulas | **Numeração:** texto antes `Aula_`, 2 dígitos, depois ` - `, no início |
| Mudar a extensão `.jpeg` para `.jpg` | Desmarque *Não alterar a extensão* → **Trocar texto:** `.jpeg` → `.jpg` |

## Perguntas frequentes e solução de problemas

**O programa demora alguns segundos para abrir.**
O tempo de abertura depende principalmente da quantidade de **fontes**
instaladas no Windows. Com muitas fontes (mais de mil), a primeira abertura pode
levar alguns segundos. Remover as fontes que você não usa (Configurações →
Personalização → Fontes) acelera a abertura.

**Apareceu "Erro ao renomear" e nada mudou.**
Algum arquivo estava aberto em outro programa ou sem permissão de alteração. O
Renomeador desfez tudo automaticamente. Feche o arquivo e tente de novo.

**Um arquivo não aparece na lista.**
Confira o **Filtro**: use `*` para mostrar tudo. Lembre-se também de que arquivos
ocultos não aparecem.

**A regra não teve efeito em alguns arquivos.**
- **Por posição:** o nome pode ser mais curto que as posições indicadas.
- **Trocar texto:** o trecho pode não existir no nome. Verifique também a opção de maiúsculas e minúsculas.
- **Remover espaço na posição:** o caractere daquela posição pode não ser um espaço. Confira na régua.

**Posso renomear arquivos de subpastas?**
Não nesta versão. O programa trabalha com os arquivos de uma pasta por vez.

**A régua mostra posições diferentes do que eu esperava.**
Verifique se *Não alterar a extensão* está marcado: nesse caso, a extensão não
entra na contagem. Lembre-se também de que, com várias regras, cada uma atua
sobre o resultado da anterior.

**Como desfaço uma renomeação de ontem?**
O botão **Desfazer último** só funciona até o programa ser fechado. Para
renomeações importantes, guarde um conjunto de regras que faça o caminho inverso
ou trabalhe com cópias.

## Direitos autorais

**Renomeador de Arquivos em Lote**, versão 1.2
Autor: **Prof. Dr Márcio Andrei Guimarães**

Copyright © 2026 Márcio Andrei Guimarães. Todos os direitos reservados.

Este software é protegido pela Lei nº 9.610/1998 (Lei de Direitos Autorais) e
pela Lei nº 9.609/1998 (Lei do Software). Nenhuma parte dele pode ser copiada,
modificada, distribuída ou vendida sem autorização prévia e por escrito do
autor. Consulte o arquivo `LICENSE`.
