using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabalhobingo
{
    class Cartela
    {
        public int[,] cartelinha = new int[5, 5];
        public bool[,] marcar = new bool[5, 5];

        public Cartela()
        {
            cartelinha[2, 2] = -1;
            marcar[2, 2] = true;
        }

        public bool VerificarNumero(int num, int j)
        {
            for (int i = 0; i < cartelinha.GetLength(0); i++)
            {
                if (cartelinha[i, j] == num)
                {
                    return true;
                }
            }

            return false;
        }

        public void PreencherCartela(Random r)
        {
            for (int i = 0; i < cartelinha.GetLength(0); i++)
            {
                for (int j = 0; j < cartelinha.GetLength(1); j++)
                {
                    if (i != 2 || j != 2)
                    {
                        int num = 0;

                        do
                        {
                            if (j == 0)
                            {
                                num = r.Next(1, 16);
                            }
                            else if (j == 1)
                            {
                                num = r.Next(16, 31);
                            }
                            else if (j == 2)
                            {
                                num = r.Next(31, 46);
                            }
                            else if (j == 3)
                            {
                                num = r.Next(46, 61);
                            }
                            else if (j == 4)
                            {
                                num = r.Next(61, 76);
                            }
                        }
                        while (VerificarNumero(num, j));

                        cartelinha[i, j] = num;
                    }
                }
            }
        }

        public void MarcarNumero(int num)
        {
            for (int i = 0; i < cartelinha.GetLength(0); i++)
            {
                for (int j = 0; j < cartelinha.GetLength(1); j++)
                {
                    if (cartelinha[i, j] == num)
                    {
                        marcar[i, j] = true;
                    }
                }
            }
        }

        public void ImprimirTitulo(char[] vetor)
        {
            for (int i = 0; i < vetor.Length; i++)
            {
                Console.Write($"{vetor[i]}\t");
            }

            Console.WriteLine();
        }

        public void MostrarCartela()
        {
            char[] bingo = { 'B', 'I', 'N', 'G', 'O' };

            ImprimirTitulo(bingo);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (marcar[i, j] == true)
                    {
                        Console.Write("X\t");
                    }
                    else
                    {
                        Console.Write($"{cartelinha[i, j]}\t");
                    }
                }

                Console.WriteLine();
            }
        }

        public bool VerificarLinha(int linha)
        {
            for (int j = 0; j < cartelinha.GetLength(1); j++)
            {
                if (marcar[linha, j] == false)
                {
                    return false;
                }
            }

            return true;
        }

        public bool VerificarColuna(int coluna)
        {
            for (int i = 0; i < cartelinha.GetLength(0); i++)
            {
                if (marcar[i, coluna] == false)
                {
                    return false;
                }
            }

            return true;
        }

        public bool VerificarCartela()
        {
            for (int linha = 0; linha < 5; linha++)
            {
                if (VerificarLinha(linha) == true)
                {
                    return true;
                }
            }

            for (int coluna = 0; coluna < 5; coluna++)
            {
                if (VerificarColuna(coluna) == true)
                {
                    return true;
                }
            }

            return false;
        }
    }

    class Jogador
    {
        public string nome;
        public int idade;
        public char sexo;
        public int total_cartelas;
        public Cartela[] cartelas = new Cartela[4];

        public Jogador(string nome, int idade, char sexo, int total_cartelas)
        {
            this.nome = nome;
            this.idade = idade;
            this.sexo = sexo;
            this.total_cartelas = total_cartelas;
        }

        public void AdicionarCartela(Cartela c)
        {
            for (int i = 0; i < cartelas.Length; i++)
            {
                if (cartelas[i] == null)
                {
                    cartelas[i] = c;
                    break;
                }
            }
        }

        public void GerarCartelas(Random r)
        {
            for (int i = 0; i < total_cartelas; i++)
            {
                Cartela nova = new Cartela();
                nova.PreencherCartela(r);
                AdicionarCartela(nova);
            }
        }

        public void MostrarCartelas()
        {
            for (int i = 0; i < total_cartelas; i++)
            {
                if (cartelas[i] != null)
                {
                    Console.WriteLine($"\nCartela {i + 1} do jogador {nome}:");
                    cartelas[i].MostrarCartela();
                }
            }

            Console.WriteLine("-----------------------------------");
        }

        public bool VerificarBingo()
        {
            for (int i = 0; i < total_cartelas; i++)
            {
                if (cartelas[i] != null && cartelas[i].VerificarCartela() == true)
                {
                    return true;
                }
            }

            return false;
        }
    }

    class Jogo
    {
        Jogador[] jogadores;
        Jogador vencedor;
        int[] numeros = new int[75];
        int numerosorteado;
        int contsorteados;

        public Jogo(Jogador[] jogadores)
        {
            this.jogadores = jogadores;
            this.vencedor = null;
            this.contsorteados = 0;
        }

        public bool VerificarNumero(int num)
        {
            for (int i = 0; i < contsorteados; i++)
            {
                if (numeros[i] == num)
                {
                    return true;
                }
            }

            return false;
        }

        public void SortearNumero(Random r)
        {
            int num;

            do
            {
                num = r.Next(1, 76);
            }
            while (VerificarNumero(num) == true);

            numerosorteado = num;
            numeros[contsorteados] = num;
            contsorteados++;

            Console.WriteLine($"\nNúmero sorteado: {numerosorteado}");
        }

        public void ProcessarNumero()
        {
            for (int i = 0; i < jogadores.Length; i++)
            {
                if (jogadores[i] != null)
                {
                    for (int j = 0; j < jogadores[i].total_cartelas; j++)
                    {
                        if (jogadores[i].cartelas[j] != null)
                        {
                            jogadores[i].cartelas[j].MarcarNumero(numerosorteado);
                        }
                    }
                }
            }
        }

        public Jogador VerificarGanhador()
        {
            for (int i = 0; i < jogadores.Length; i++)
            {
                if (jogadores[i] != null && jogadores[i].VerificarBingo() == true)
                {
                    return jogadores[i];
                }
            }

            return null;
        }

        public void Rodadas()
        {
            Random r = new Random();

            vencedor = null;

            while (vencedor == null && contsorteados < 75)
            {
                SortearNumero(r);
                ProcessarNumero();
                vencedor = VerificarGanhador();
            }

            FimdeJogo();
        }

        public void FimdeJogo()
        {
            if (vencedor != null)
            {
                Console.WriteLine("\n===================================");
                Console.WriteLine("             BINGO!");
                Console.WriteLine("===================================");
                Console.WriteLine($"Vencedor: {vencedor.nome}");
                Console.WriteLine($"Idade: {vencedor.idade}");
                Console.WriteLine($"Sexo: {vencedor.sexo}");
                Console.WriteLine("\nCartelas do vencedor:");
                vencedor.MostrarCartelas();
            }
            else
            {
                Console.WriteLine("Todos os números foram sorteados.");
                Console.WriteLine("Não houve vencedor.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int num;

            Cartela imprimir = new Cartela();

            char[] bingo = { 'B', 'I', 'N', 'G', 'O' };

            imprimir.ImprimirTitulo(bingo);

            Console.WriteLine("Informe a quantidade de jogadores na partida (Mínimo 2 e Máximo 5):");
            num = int.Parse(Console.ReadLine());

            while (num < 2 || num > 5)
            {
                Console.WriteLine("Quantidade de jogadores inválida!");
                Console.WriteLine("Informe a quantidade de jogadores (Mínimo 2 e Máximo 5):");
                num = int.Parse(Console.ReadLine());
            }

            Jogador[] jogadores = new Jogador[num];

            Random r = new Random();

            for (int i = 0; i < jogadores.Length; i++)
            {
                Console.WriteLine($"\nInforme o nome do jogador {i + 1}:");
                string nome = Console.ReadLine();

                Console.WriteLine($"Informe a idade do jogador {i + 1}:");
                int idade = int.Parse(Console.ReadLine());

                Console.WriteLine($"Informe o sexo do jogador {i + 1} (M ou F):");
                char sexo = char.ToUpper(char.Parse(Console.ReadLine()));

                while (sexo != 'M' && sexo != 'F')
                {
                    Console.WriteLine("Sexo inválido! Informe M ou F:");
                    sexo = char.ToUpper(char.Parse(Console.ReadLine()));
                }

                Console.WriteLine($"Informe a quantidade de cartelas do jogador {i + 1} (Máximo 4):");
                int total_cartelas = int.Parse(Console.ReadLine());

                while (total_cartelas < 1 || total_cartelas > 4)
                {
                    Console.WriteLine("Quantidade de cartelas inválida!");
                    Console.WriteLine("Informe uma quantidade entre 1 e 4:");
                    total_cartelas = int.Parse(Console.ReadLine());
                }

                jogadores[i] = new Jogador(nome, idade, sexo, total_cartelas);

                jogadores[i].GerarCartelas(r);
            }

            for (int i = 0; i < jogadores.Length; i++)
            {
                jogadores[i].MostrarCartelas();
            }

            Jogo jogo = new Jogo(jogadores);

            Console.WriteLine("\nPressione ENTER para iniciar o bingo.");
            Console.ReadLine();

            jogo.Rodadas();
        }
    }
}