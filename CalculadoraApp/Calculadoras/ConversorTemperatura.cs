using System; 

namespace CalculadoraApp.Calculadoras
{
    public class ConversorTemperatura
    {
        public static void Executar()
        {
            int op;

            do
            {
                Console.Clear();
                Console.WriteLine("<<< CONVERSOR DE TEMPERATURA >>>");
                Console.WriteLine("1 - Celsius para Fahrenheit");
                Console.WriteLine("2 - Fahrenheit para Celsius");
                Console.WriteLine("0 - Voltar ao Menu Principal");
                Console.Write("Escolha uma opção: ");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        CelsiusParaFahrenheit();
                        break;

                    case 2:
                        FahrenheitParaCelsius();
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        break;

                }
            } while (op != 0);

        } 
        
        static void CelsiusParaFahrenheit()
        {
            Console.WriteLine("Digite a temperatura em Celsius: ");
            double celsius = double.Parse(Console.ReadLine());

            double fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine($"Resultado: {fahrenheit} °F");
            Console.ReadKey();
        }

        static void FahrenheitParaCelsius()
        {
            Console.WriteLine("Digite a temperatura em Fahrenheit: ");
            double fahrenheit = double.Parse(Console.ReadLine());

            double celsius = (fahrenheit - 32) * 5 / 9;

            Console.WriteLine($"Resultado: {celsius:F2} °C");
            Console.ReadKey();
        }
    }
}
