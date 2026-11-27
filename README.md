# Jogo de Bingo em C#

Projeto de um jogo de Bingo desenvolvido em C# como atividade acadêmica, com o objetivo de aplicar conceitos de lógica de programação e Programação Orientada a Objetos.

## Sobre o projeto

O sistema simula uma partida de Bingo entre 2 e 5 jogadores. Cada participante pode escolher a quantidade de cartelas que deseja utilizar, respeitando o limite de 4 cartelas por jogador.

As cartelas são preenchidas automaticamente com números aleatórios, seguindo a distribuição tradicional do Bingo. Durante a partida, os números são sorteados e as cartelas dos jogadores são atualizadas automaticamente.

O jogo identifica o vencedor quando um jogador completa uma linha ou coluna da cartela.

## Funcionalidades

- Cadastro de 2 a 5 jogadores.
- Registro de nome, idade e sexo dos participantes.
- Escolha de 1 a 4 cartelas por jogador.
- Geração automática de cartelas com números aleatórios.
- Distribuição dos números conforme as colunas B, I, N, G e O.
- Sorteio de números de 1 a 75 sem repetição.
- Marcação automática dos números sorteados.
- Verificação de linhas e colunas completas.
- Identificação e exibição do vencedor.

## Tecnologias utilizadas

- C#
- .NET
- Programação Orientada a Objetos

## Estrutura do projeto

O projeto está organizado em três classes principais:

### Cartela

Responsável pela criação e gerenciamento das cartelas.

Principais responsabilidades:
- Preencher as cartelas com números aleatórios.
- Verificar números existentes.
- Marcar os números sorteados.
- Exibir as cartelas.
- Verificar linhas e colunas completas.

### Jogador

Responsável pelo gerenciamento dos participantes.

Principais responsabilidades:
- Armazenar os dados dos jogadores.
- Gerar e adicionar cartelas.
- Exibir as cartelas de cada participante.
- Verificar se alguma cartela completou o Bingo.

### Jogo

Responsável pelo gerenciamento da partida.

Principais responsabilidades:
- Realizar o sorteio dos números.
- Evitar números repetidos.
- Distribuir os números sorteados entre as cartelas.
- Identificar o vencedor.
- Finalizar a partida.

## Como executar

1. Clone este repositório:

   ```bash
   git clone URL_DO_REPOSITORIO
   ```

2. Abra o projeto em uma IDE compatível com C#, como Visual Studio.

3. Execute o projeto.

4. Informe os dados dos jogadores e a quantidade de cartelas desejada.

5. Pressione ENTER para iniciar a partida.

## Conceitos aplicados

Durante o desenvolvimento foram trabalhados conceitos como:

- Classes e objetos.
- Construtores.
- Atributos e métodos.
- Encapsulamento básico.
- Vetores e matrizes.
- Matrizes bidimensionais.
- Laços de repetição (`for`, `while` e `do while`).
- Estruturas condicionais (`if`).
- Métodos com parâmetros e retorno.
- Manipulação de objetos e arrays de objetos.
- Geração de números aleatórios.

## Objetivo acadêmico

Este projeto foi desenvolvido como exercício prático para aprimorar os conhecimentos em C#, lógica de programação e Programação Orientada a Objetos, utilizando a simulação de uma partida de Bingo como aplicação prática.

---

Desenvolvido por **Maria Clara Melchior**
