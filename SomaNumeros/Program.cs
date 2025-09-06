using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomaNumeros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int soma = 0;
            for (int i = 0; i <= 10; i++)
            {
                soma = soma + i;
            }
            Console.WriteLine("A soma dos números de 1 a 10 é: " + soma);
        }
    }
}
