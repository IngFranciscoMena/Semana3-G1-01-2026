using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraPilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Inicializar una pila

            Stack<string> nombres = new Stack<string>();

            // añadir elementos a la pila

            nombres.Push("Maria");
            nombres.Push("Juan");
            nombres.Push("Carlos");
            nombres.Push("Karen");

            // extraer un elemento de la pila

            Console.WriteLine(nombres.Pop()); // Karen

            // mostrar el siguiente elmento en la pila
            Console.WriteLine(new string('-', 20));
            Console.WriteLine("Siguiente elemento en la pila...");
            Console.WriteLine(nombres.Peek()); // 
            Console.WriteLine($"N° de elementos restantes en la pila: {nombres.Count} "); // 

        }
    }
}
