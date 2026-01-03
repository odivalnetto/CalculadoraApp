using System;

namespace CalculadoraApp.Calculadoras
{
    public class ConversorDeMedidas
    {
        public static void Executar()
        {
     
                Console.WriteLine("<<< Conversor de Medidas >>>");

                Console.Write("Informe o modelo da medida (km, mt, kg, g): ");
                string medida = Console.ReadLine().Trim().ToLower();

                Console.Write("Em qual medida deseja converter? (km, mt, kg, g): ");
                string conv = Console.ReadLine().Trim().ToLower();

                Console.Write("Informe o valor: ");
                double valor = Convert.ToDouble(Console.ReadLine());


                switch (medida)
                {
                    case "km":
                        if (conv == "mt")
                        {
                            Console.Write("O resultado:  " + (valor * 1000) + " mt");

                        }
                        else
                        {
                            Console.WriteLine("Conversão Inválida!");

                        }
                        break;


                    case "mt":
                        if (conv == "km")
                        {
                            Console.Write("Resultado: " + (valor / 1000) + " km");

                        }
                        else
                        {
                            Console.WriteLine("Conversão inválida!");

                        }
                        break;

                    case "kg":
                        if (conv == "g")
                        {
                            Console.Write("Resultado: " + (valor * 1000) + "g");

                        }
                        else
                        {
                            Console.WriteLine("Conversão inválida!");

                        }
                        break;

                    case "g":
                        if (conv == "kg")
                        {
                            Console.Write("Resultado: " + (valor / 1000) + "kg");

                        }
                        else
                        {
                            Console.WriteLine("Conversão inválida!");

                        }
                        break;

                    default:
                        Console.WriteLine("Medida inválida!");
                        break;












                }
            }
        }

    }


