using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraColas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // inicializar una cola de tipo string

            Queue<string> documentos = new Queue<string>();

            // ingresar los documentos a imprimir

            documentos.Enqueue("Ejercicios de Matemática.pdf"); // 1°
            documentos.Enqueue("Gráficas de Estadistica 1.pdf"); // 2°
            documentos.Enqueue("Ejercicio Programacion 1.pdf"); // 3°

            // mostrar el primer elemento en ser impreso

            Console.WriteLine(documentos.Dequeue()); // 1°
            Console.WriteLine(documentos.Dequeue()); // 2°

            // mostrar el siguiente elemento a imprimir sin eliminarlo

            Console.WriteLine(new string('-', 20)+"\nDocumento en cola....\n" + documentos.Peek()); // 3°
            Console.WriteLine($"N° de elementos en cola: {documentos.Count}"); // 1



        }
    }
}
