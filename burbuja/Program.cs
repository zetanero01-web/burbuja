using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burbuja
{
    internal class Program
    {
        static int[] numeros = { 5, 10, 1, 3, 50, 7 };
        static void Main(string[] args)
        {
            insertar();
            Console.WriteLine("desordenados");
            mostrar();
            Console.WriteLine();
            Console.WriteLine("ordenados");
            ordenburbuja();
        }
        static void insertar()
        {
            Console.WriteLine("Ingrese la longitud :");
            int longitud = int.Parse(Console.ReadLine());
            numeros=new int[longitud];
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine("Ingrese el "+(i+1)+"° numero: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
        }
        static void mostrar()
        {
            for (int i = 0; i < numeros.Length; i++) 
            {
                Console.Write (numeros[i]);
                if (i < numeros.Length - 1) 
                {
                    Console.Write(" - ");
                }
            }
        }
        static void ordenburbuja()
        {
            for (int i = 0; i < numeros.Length; i++) 
            {
                for (int j = 0; j < numeros.Length - 1; j++) 
                {
                    if (numeros[j] > numeros[j+1])
                    {
                        int tempo = numeros[j];
                        numeros[j] = numeros[j+1];
                        numeros[j+1] = tempo;
                    }
                }
            }
            mostrar();
            
        }
    }
}
