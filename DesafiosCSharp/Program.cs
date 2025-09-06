using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculoIMC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calcule o seu IMC!");

            Console.Write("Insira o seu peso em quilogramas:");
            double peso = Convert.ToDouble(Console.ReadLine());

            Console.Write("Insira a sua altura em metros:");
            double altura = Convert.ToDouble(Console.ReadLine());

            var imc = peso / (altura * altura);

            Console.WriteLine("O seu IMC é: " + imc);

        }
    }
}

