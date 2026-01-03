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

                Console.Clear();
                Console.WriteLine(" <<< MENU PRINCIPAL >>>");
                Console.WriteLine("1 - Calculadora Simples");
                Console.WriteLine("2 - Conversor de Medidas");
                Console.WriteLine("3 - Calculadora IMC");
                Console.WriteLine("4 - Conversor de Temperaturas");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("Escolha uma opção: ");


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


                Console.WriteLine(")\nPressione ENTER para voltar ao menu...");
                Console.ReadLine();
            }
        }
    }
}
