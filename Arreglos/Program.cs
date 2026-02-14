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
                Console.WriteLine("1. Ingresar notas del ciclo\n2. Mostrar notas\n3. Editar Notas\n4. Promedio\n0.Salir");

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
                            EditarNotas();
                            break;
                        case 4:
                            Promedio();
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

        static void EditarNotas()
        {
            MostrarNotas();

            while (true)
            {
                Console.WriteLine("Seleccione la nota a editar:");

                // Validacion de entrada de usuario
                if (int.TryParse(Console.ReadLine(), out int posicion))
                {
                    // Validacion de rangos
                    if (posicion >= 1 && posicion <= calificaciones.Length)
                    {
                        while (true)
                        {
                            Console.WriteLine("Ingrese la nueva nota: ");
                            // Validacion de entrada de usuario
                            if (!double.TryParse(Console.ReadLine(), out double nuevaNota)){
                                Console.WriteLine("La nota ingresa es invalida. Intentelo de nuevo");
                                continue;
                            }

                            // Validacion de rangos
                            if (!(nuevaNota >= 0 && nuevaNota <= 10))
                            {
                                Console.WriteLine("La nota debe estar en el rango de 1 a 10");
                                continue;
                            }

                            // Editar la nota
                            calificaciones[posicion-1] = nuevaNota;
                            break;
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Debe seleccionar una nota correcta.");
                    }
                }
                else
                {
                    Console.WriteLine("La nota ingresa es invalida. Intentelo de nuevo");
                }
            }

        }

        static void Promedio()
        {
            // Promedio = suma de los valores del arreglo / numero de elementos
            double promedio = calificaciones.Average();

            Console.WriteLine($"Promedio: {promedio}");
        }
    }
}
