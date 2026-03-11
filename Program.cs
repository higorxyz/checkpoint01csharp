using System;

class Program
{
    static void Main(string[] args)
    {
        string Opcao;
        bool ContinuarExecutando = true;

        do
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Calculadora (Adição / Subtração / Multiplicação / Divisão)  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("  1 - Adição");
            Console.WriteLine("  2 - Subtração");
            Console.WriteLine("  3 - Multiplicação");
            Console.WriteLine("  4 - Divisão");
            Console.WriteLine("  5 - Sair");
            Console.WriteLine();
            Console.Write("Digite a opção desejada: ");

            Opcao = Console.ReadLine() ?? string.Empty;

            if (Opcao == "5")
            {
                ContinuarExecutando = false;
                Console.WriteLine();
                Console.WriteLine("Encerrando a calculadora. Até logo!");
                break;
            }

            if (Opcao != "1" && Opcao != "2" && Opcao != "3" && Opcao != "4")
            {
                Console.WriteLine();
                Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar novamente.");
                Console.ReadKey();
                continue;
            }

            Console.WriteLine();
            Console.Write("Digite o primeiro número: ");
            string EntradaPrimeiroNumero = Console.ReadLine() ?? string.Empty;

            Console.Write("Digite o segundo número: ");
            string EntradaSegundoNumero = Console.ReadLine() ?? string.Empty;

            bool PrimeiroValido = double.TryParse(EntradaPrimeiroNumero, out double PrimeiroNumero);
            bool SegundoValido  = double.TryParse(EntradaSegundoNumero,  out double SegundoNumero);

            if (!PrimeiroValido || !SegundoValido)
            {
                Console.WriteLine();
                Console.WriteLine("Entrada inválida! Digite apenas valores numéricos.");
                Console.WriteLine("Pressione qualquer tecla para continuar.");
                Console.ReadKey();
                continue;
            }

            double Resultado    = 0;
            string NomeOperacao = string.Empty;
            string Simbolo      = string.Empty;

            switch (Opcao)
            {
                case "1":
                    Resultado    = PrimeiroNumero + SegundoNumero;
                    NomeOperacao = "Adição";
                    Simbolo      = "+";
                    break;

                case "2":
                    Resultado    = PrimeiroNumero - SegundoNumero;
                    NomeOperacao = "Subtração";
                    Simbolo      = "-";
                    break;

                case "3":
                    Resultado    = PrimeiroNumero * SegundoNumero;
                    NomeOperacao = "Multiplicação";
                    Simbolo      = "*";
                    break;

                case "4":
                    NomeOperacao = "Divisão";
                    Simbolo      = "/";
                    if (SegundoNumero == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Erro: Divisão por zero não é permitida!");
                        Console.WriteLine("Pressione qualquer tecla para continuar.");
                        Console.ReadKey();
                        continue;
                    }
                    Resultado = PrimeiroNumero / SegundoNumero;
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("══════════════════════════════════════");
            Console.WriteLine($"  Operação : {NomeOperacao}");
            Console.WriteLine($"  {PrimeiroNumero} {Simbolo} {SegundoNumero} = {Resultado}");
            Console.WriteLine("══════════════════════════════════════");
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar.");
            Console.ReadKey();

        } while (ContinuarExecutando);
    }
}
