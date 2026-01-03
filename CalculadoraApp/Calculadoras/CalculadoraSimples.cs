using System;

namespace CalculadoraApp.Calculadoras
{
    public class CalculadoraSimples
    {
        public static void Executar()
        {
            
           
            
                Console.WriteLine("<<< CALCULADORA SIMPLES >>>");

                Console.Write("Informe o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Informe o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                string soma;
                string sub;
                string mult;
                string div;


                Console.Write("Informe a operação desejada (soma, sub, mult, div): ");
                string op = Console.ReadLine().Trim().ToLower();

                double resultado;

               switch (op)
            {
                case "soma":
                   resultado = num1 + num2;
                    Console.WriteLine($"Resultado: {resultado}");
                    break;


                case "sub":
                    resultado = num1 - num2;
                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case "mult":
                    resultado = num1 * num2;
                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                case "div":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Informe outro valor");
                        break;
                    }

                    resultado = num1 / num2;
                    Console.WriteLine($"Resultado: {resultado}");
                    break;

                default:
                    Console.WriteLine("Operação inválida!");
                    break;
            }
                
                    





            

        }
    }
    }

