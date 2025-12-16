using System;
using System.Collections.Generic;
using System.Text;

namespace JogoDaVelha
{
    internal class Jogo
    {

        public char jogadorAtual = 'X';
        public char[,] tabuleiro = new char[3, 3];

        static readonly int[][] vitorias =
{
        new int[] { 0, 0, 0, 1, 0, 2 }, // A1 A2 A3
        new int[] { 1, 0, 1, 1, 1, 2 }, // B1 B2 B3
        new int[] { 2, 0, 2, 1, 2, 2 }, // C1 C2 C3

        new int[] { 0, 0, 1, 0, 2, 0 }, // A1 B1 C1
        new int[] { 0, 1, 1, 1, 2, 1 }, // A2 B2 C2
        new int[] { 0, 2, 1, 2, 2, 2 }, // A3 B3 C3

        new int[] { 0, 0, 1, 1, 2, 2 }, // A1 B2 C3
        new int[] { 0, 2, 1, 1, 2, 0 }  // A3 B2 C1
};

        public void Iniciar()
        {
            resetarJogo();

            while (true)
            {
                MostrarTabuleiro();

                Console.WriteLine($"Jogador {jogadorAtual}, escolha uma casa (ex: A1)");
                string entrada = Console.ReadLine().ToUpper();

                if (!ConverterEntrada(entrada, out int linha, out int coluna))
                {
                    Console.WriteLine("Entrada inválida!");
                    continue;
                }

                if (tabuleiro[linha, coluna] != ' ')
                {
                    Console.WriteLine("Posição já ocupada!");
                    continue;
                }

                tabuleiro[linha, coluna] = jogadorAtual;

                if (verificarVitoria(tabuleiro, jogadorAtual))
                {
                    MostrarTabuleiro();
                    Console.WriteLine($"🏆 Jogador {jogadorAtual} venceu!");
                    Console.WriteLine("Pressione Enter para reiniciar o jogo.");
                    Console.ReadLine();
                    break;
                }

                if (verificarEmpate(tabuleiro))
                {
                    MostrarTabuleiro();
                    Console.WriteLine("🤝 Empate!");
                    Console.WriteLine("Pressione Enter para reiniciar o jogo.");
                    Console.ReadLine();
                    break;
                }

                mudarJogador();
            }
        }





        static bool ConverterEntrada(string entrada, out int linha, out int coluna)
        {
            linha = coluna = -1;

            if (entrada.Length != 2)
                return false;

            linha = entrada[0] switch
            {
                'A' => 0,
                'B' => 1,
                'C' => 2,
                _ => -1
            };

            coluna = entrada[1] switch
            {
                '1' => 0,
                '2' => 1,
                '3' => 2,
                _ => -1
            };

            return linha != -1 && coluna != -1;
        }

        private void resetarJogo()
        {
            iniciarTabuleiro();
            Console.Clear();
            jogadorAtual = 'X';
        }

        private void iniciarTabuleiro()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    tabuleiro[i, j] = ' ';
                }
            }   
        }

        private void mudarJogador()
        {
            jogadorAtual = (jogadorAtual == 'X') ? 'O' : 'X';
        }


        static bool verificarVitoria(char[,] tabuleiro, char jogador)
        {
            foreach (var vitoria in vitorias)
            {
                if (tabuleiro[vitoria[0], vitoria[1]] == jogador &&
                    tabuleiro[vitoria[2], vitoria[3]] == jogador &&
                    tabuleiro[vitoria[4], vitoria[5]] == jogador)
                {
                    return true;
                }
            }
            return false;
        
            }


        static bool verificarEmpate(char[,] tabuleiro)
        {
            foreach (var celula in tabuleiro)
            {
                if (celula == ' ')
                {
                    return false;
                }
            }
            return true;
        }


            private void MostrarTabuleiro()
        {
            Console.WriteLine("   1   2   3");
            Console.WriteLine($"A  {tabuleiro[0, 0]} | {tabuleiro[0, 1]} | {tabuleiro[0, 2]}");
            Console.WriteLine("  ---+---+---");
            Console.WriteLine($"B  {tabuleiro[1, 0]} | {tabuleiro[1, 1]} | {tabuleiro[1, 2]}");
            Console.WriteLine("  ---+---+---");
            Console.WriteLine($"C  {tabuleiro[2, 0]} | {tabuleiro[2, 1]} | {tabuleiro[2, 2]}");
        }

      }
    }

