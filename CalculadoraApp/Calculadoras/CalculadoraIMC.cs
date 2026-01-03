using System;
using System.Globalization;

namespace CalculadoraApp.Calculadoras
{
    public class CalculadoraIMC
    {
        public static void Executar()
        {
            Console.WriteLine("<<< CALCULADORA IMC >>>");

            Console.WriteLine("Informe a sua altura (em metros): ");
            double altura = double.Parse(
                Console.ReadLine(),
                new CultureInfo("pt-BR")
                );

            Console.WriteLine("Informe o seu peso (em kg): ");
            double peso = double.Parse(
                Console.ReadLine(),
                new CultureInfo("pt-BR")
                );

            double imc = peso / (altura * altura);

            Console.WriteLine($"Seu IMC é: {imc:F2}");

        }
    }
}
    
