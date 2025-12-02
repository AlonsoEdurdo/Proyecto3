using System;

namespace Actividad2U2
{
    class Program
    {
        static void Main(string[] args)
        {
            int a, b, c;
            Console.WriteLine("Inserte el primer numero: ");
            a = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Inserte el segundo numero: ");
            b = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Inserte el tercer numero: ");
            c = Int32.Parse(Console.ReadLine());

            combinaciones(a, b, c);
            acumulativo(a, b, c);
        }
        public static void combinaciones(int a, int b, int c)
        {
            int p = (3 * 2 * 1);
            Console.WriteLine("");
            Console.WriteLine("El total de combinaciones existentes es: " + p);
            Console.WriteLine("Combinaciones: " +(a,b,c)+", "+(a,c,b) + ", " + (b,a,c) + ", " + (b,c,a)
                + ", " + (c,a,b) + ", " + (c,b,a));
            Console.WriteLine("");
        }

        public static void acumulativo(int a, int b, int c)
        {
            int total;
            total = (a + b + c);
            Console.WriteLine("La suma acumulativa de los tres numeros es: " + a + ", " + (a + b) + ", "+ (total));
        }
    }
}
