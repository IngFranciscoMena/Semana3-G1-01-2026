using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    internal class Program
    {
        static double[] calificaciones = new double[3];

        static void Main(string[] args)
        {
            do
            {
                Console.WriteLine("Seleccione una opción");
                Console.WriteLine("1. Ingresar notas del ciclo\n2. Mostrar notas\n3. Editar Notas\n0.Salir");

                if(int.TryParse(Console.ReadLine(), out int opcion))
                {
                    // Estructura de control switch
                    switch (opcion)
                    {
                        case 0:
                            Console.WriteLine("Gracias por utilizar el sistema de calificaciones!");
                            return;
                        case 1:
                            IngresarNotas();
                            break;
                        case 2:
                            MostrarNotas();
                            break;                            
                        case 3:
                            Console.WriteLine("En progreso...");
                            break;
                        default:
                            Console.WriteLine("Opción inválida");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción inválida");
                }

            } while (true);
        }

        static void IngresarNotas()
        {
            for (int i = 0; i < calificaciones.Length; i++)
            {
                while (true)
                {
                    Console.WriteLine($"Ingresa la nota {i + 1}:"); //Ingresa la nota i:

                    if (double.TryParse(Console.ReadLine(), out double nota))
                    {
                        if (nota >= 0 && nota <= 10)
                        {
                            calificaciones[i] = nota; // poscion i del arreglo y va agregar la nota
                            break;
                        }
                        else
                        {
                            Console.WriteLine("La nota debe estar entre 0 y 10");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida, por favor ingresa un número válido");
                    }
                }
            }
        }

        static void MostrarNotas()
        {
            Console.WriteLine("Las notas ingresadas son:");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.WriteLine($"Nota {i + 1}: {calificaciones[i]}");
            }
        }


    }
}
