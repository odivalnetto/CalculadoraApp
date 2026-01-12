// See https://aka.ms/new-console-template for more information

using System;
using CalculadoraApp.Calculadoras;
using CalculadoraApp.Calculadoras;


namespace CalculadoraApp
{
    class Menu
    {
        static void Main()
        {

            while (true)
            {

                string[] menu =
                {
                    "<<< MENU DE CALCULADORAS >>>",
                    "1 - Calculadora Simples",
                    "2 - Conversor de Medidas",
                    "3 - Calculadora de IMC",
                    "4 - Conversor de Temperatura",
                    "0 - Sair"
                };

                for (int i = 0; i < menu.Length; i++)
                {
                    Console.WriteLine(menu[i]);

                }

                Console.WriteLine("\nEscolha uma opção; ");
                string opcao = Console.ReadLine();


                Console.Clear();

                switch (opcao)
                {
                    case "1":

                        CalculadoraSimples.Executar();
                        break;

                    case "2":

                        ConversorDeMedidas.Executar();
                        break;

                    case "3":
                        
                        CalculadoraIMC.Executar();
                        break;

                    case "4":

                        ConversorTemperatura.Executar();
                        break;

                    case "0":

                        Console.WriteLine("Saindo do programa...");
                        return;

                    default:
                        Console.WriteLine("Opção Inválida!");
                        break;


                }


                Console.WriteLine("\nPressione ENTER para voltar ao menu...");
                Console.ReadLine();
            }
        }
    }
}
