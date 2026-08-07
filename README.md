# 🎮 Jogo da Forca em C#

Um jogo da forca clássico, feito em C# rodando no console, como projeto de estudo e portfólio.

## 📋 Sobre o projeto

Este projeto foi desenvolvido para praticar conceitos fundamentais de programação orientada a objetos em C#, incluindo:

- Encapsulamento de regras de jogo em uma classe (`Forca`)
- Uso de `HashSet` para controlar letras já tentadas
- LINQ para verificar vitória e formatar strings
- Desenho ASCII dinâmico da forca conforme os erros do jogador
- Loop de jogo com validação de entrada do usuário

## 🚀 Como executar

Pré-requisitos: [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
git clone https://github.com/SEU-USUARIO/jogo-da-forca.git
cd jogo-da-forca
dotnet run
```

## 🕹️ Como jogar

1. O jogo sorteia uma palavra aleatória de um banco de palavras.
2. Digite uma letra por vez tentando descobrir a palavra.
3. Cada letra errada desenha uma parte da forca.
4. Você vence se descobrir a palavra antes de errar 6 vezes.

## 🛠️ Tecnologias utilizadas

- C#
- .NET

## 📌 Possíveis melhorias futuras

- Adicionar dificuldade (palavras curtas/longas)
- Salvar pontuação em arquivo ou banco de dados
- Permitir que o jogador escolha a categoria das palavras

## 👤 Autor

Daniel Gonçalves Sefrian
[GitHub](https://github.com/Sefrian-coder)