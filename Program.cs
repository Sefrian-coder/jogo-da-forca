using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDaForca
{
    // Classe que representa o estado e as regras do jogo
    class Forca
    {
        private readonly string palavraSecreta;
        private readonly HashSet<char> letrasCorretas = new HashSet<char>();
        private readonly HashSet<char> letrasErradas = new HashSet<char>();
        private readonly int tentativasMaximas;

        public Forca(string palavra, int tentativasMaximas = 6)
        {
            palavraSecreta = palavra.ToUpper();
            this.tentativasMaximas = tentativasMaximas;
        }

        public bool Venceu => palavraSecreta.All(letra => letrasCorretas.Contains(letra));
        public bool Perdeu => letrasErradas.Count >= tentativasMaximas;
        public bool JogoTerminou => Venceu || Perdeu;
        public int TentativasRestantes => tentativasMaximas - letrasErradas.Count;

        public void Tentar(char letra)
        {
            letra = char.ToUpper(letra);

            if (palavraSecreta.Contains(letra))
                letrasCorretas.Add(letra);
            else
                letrasErradas.Add(letra);
        }

        public bool LetraJaTentada(char letra)
        {
            letra = char.ToUpper(letra);
            return letrasCorretas.Contains(letra) || letrasErradas.Contains(letra);
        }

        public string PalavraMascarada()
        {
            return string.Join(" ", palavraSecreta.Select(c =>
                letrasCorretas.Contains(c) ? c.ToString() : "_"));
        }

        public string LetrasErradasFormatadas()
        {
            return letrasErradas.Count == 0 ? "(nenhuma)" : string.Join(", ", letrasErradas.OrderBy(c => c));
        }

        public string PalavraCompleta() => palavraSecreta;

        // Desenho da forca de acordo com o número de erros
        public void DesenharForca()
        {
            string[] estagios = new string[]
            {
                @"
   +---+
   |   |
       |
       |
       |
       |
=========",
                @"
   +---+
   |   |
   O   |
       |
       |
       |
=========",
                @"
   +---+
   |   |
   O   |
   |   |
       |
       |
=========",
                @"
   +---+
   |   |
   O   |
  /|   |
       |
       |
=========",
                @"
   +---+
   |   |
   O   |
  /|\  |
       |
       |
=========",
                @"
   +---+
   |   |
   O   |
  /|\  |
  /    |
       |
=========",
                @"
   +---+
   |   |
   O   |
  /|\  |
  / \  |
       |
========="
            };

            int erros = letrasErradas.Count;
            Console.WriteLine(estagios[Math.Min(erros, estagios.Length - 1)]);
        }
    }

    class Program
    {
        static readonly List<string> BancoDePalavras = new List<string>
        {
            "PROGRAMACAO", "GITHUB", "TECLADO", "VARIAVEL", "FUNCAO",
            "COMPILADOR", "ALGORITMO", "INTERFACE", "BANCO", "OBJETO"
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool jogarNovamente = true;

            Console.WriteLine("=== JOGO DA FORCA ===\n");

            while (jogarNovamente)
            {
                JogarPartida();

                Console.Write("\nQuer jogar de novo? (S/N): ");
                string resposta = Console.ReadLine()?.Trim().ToUpper() ?? "N";
                jogarNovamente = resposta == "S";
                Console.WriteLine();
            }

            Console.WriteLine("Obrigado por jogar! Até a próxima.");
        }

        static void JogarPartida()
        {
            Random random = new Random();
            string palavraEscolhida = BancoDePalavras[random.Next(BancoDePalavras.Count)];
            Forca jogo = new Forca(palavraEscolhida);

            while (!jogo.JogoTerminou)
            {
                Console.Clear();
                jogo.DesenharForca();
                Console.WriteLine($"\nPalavra: {jogo.PalavraMascarada()}");
                Console.WriteLine($"Letras erradas: {jogo.LetrasErradasFormatadas()}");
                Console.WriteLine($"Tentativas restantes: {jogo.TentativasRestantes}");
                Console.Write("\nDigite uma letra: ");

                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada) || entrada.Length != 1 || !char.IsLetter(entrada[0]))
                {
                    Console.WriteLine("Digite apenas uma letra válida. Pressione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                char letra = entrada[0];

                if (jogo.LetraJaTentada(letra))
                {
                    Console.WriteLine("Você já tentou essa letra! Pressione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                jogo.Tentar(letra);
            }

            Console.Clear();
            jogo.DesenharForca();

            if (jogo.Venceu)
            {
                Console.WriteLine($"\nVocê venceu! A palavra era: {jogo.PalavraCompleta()}");
            }
            else
            {
                Console.WriteLine($"\nVocê perdeu! A palavra era: {jogo.PalavraCompleta()}");
            }
        }
    }
}