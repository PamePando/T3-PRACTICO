using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolucionArreglo
{
    
    class Program
    {
        static void Main(string[] args)
        {
           
            Random rand = new Random();

            
            Console.Write("Ingrese la longitud del arreglo (n): ");
            int n;

            
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Entrada no válida. Ingrese un número entero positivo: ");
            }

            
            int[] arreglo = new int[n];

            
            Console.WriteLine($"Generando {n} elementos aleatorios (0-20)...");
            for (int i = 0; i < arreglo.Length; i++)
            {
                
                arreglo[i] = rand.Next(0, 21);
            }

           
            Console.WriteLine("\n--- Elementos del Arreglo ---");
            
            Console.WriteLine($"[{string.Join(", ", arreglo)}]");
           


            
            Console.Write("\nIngrese el número que desea buscar en el arreglo: ");
            int numeroBuscado;

            while (!int.TryParse(Console.ReadLine(), out numeroBuscado))
            {
                Console.Write("Entrada no válida. Ingrese un número entero: ");
            }

            Console.WriteLine($"\nBuscando el número {numeroBuscado}...");

            bool encontrado = false; 
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i] == numeroBuscado)
                {
                    Console.WriteLine($"-> Elemento encontrado en el índice: {i}");
                    encontrado = true; 
                }
            }

           
            if (!encontrado)
            {
                Console.WriteLine("-> Elemento no encontrado en el arreglo.");
            }

            
            Console.WriteLine("\nPresione Enter para salir...");
            Console.ReadLine();
        }
    }
}