using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructuraArrayList
{
    internal class Program
    {
        // Crear un ArrayList estatico
        static ArrayList libros = new ArrayList();

        // Clase Libro
        class Libro // declaracion de clase | class Libro: | libro = Libro()
        {
            // propiedades o atributos
            public string titulo; // protected, private, public
            public int añoPublicacion;

            // metodos o comportamientos
            public override string ToString() // Polimorfismo
            {
                return $"Titulo: {titulo}\nAño Publicación: {añoPublicacion}";
            }
        }

        static void Main(string[] args)
        {
            // menu
            do
            {
                Console.WriteLine("Ingrese una opcion:\n"+ new string('-', 10));
                Console.WriteLine("1. Ingresar libro\n2. Mostrar libros\n0. Salir");
                // Validacion de entrada
                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 0:
                            Console.WriteLine("Hasta pronto!");
                            return;
                        case 1:
                            InsertarLibro();
                            break;
                        case 2:
                            MostrarLibros();
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("La opción ingresada es invalida. Intentelo de nuevo");
                }
                Console.WriteLine(new string('-', 10));
            }
            while (true);
        }

        static void InsertarLibro()
        {
            // crear un objeto Libro
            Libro libro = new Libro();

            // Ingresar la propiedad titulo
            Console.WriteLine("Ingresa el titulo del libro:");
            string titulo = Console.ReadLine();

            libro.titulo = titulo;

            // Ingresar la propiedad añoPublicacion
            while (true)
            {
                Console.WriteLine("Ingresa el año de publicacion:");

                // validar la entrada
                if(!int.TryParse(Console.ReadLine(), out int año))
                {
                    Console.WriteLine("Error, debe ingresar un año en formato numerico");
                    continue;
                }

                // validar el rango del año 0 en adelante
                if (año < 0)
                {
                    Console.WriteLine("Error, el rango permitido es desde el año 0 en adelante");
                    continue;
                }

                libro.añoPublicacion = año;
                break;
            }

            // Agregar el libro a un ArrayList
            libros.Add(libro);

            // podemos agregar cualquier tipo de dato
            libros.Add(20);
            libros.Add("Hola Mundo");
            libros.Add(false);
        }

        static void MostrarLibros()
        {
            Console.WriteLine("Listado de Libros\n" + new string('-', 10));

            // Iterar el listado de libros
            foreach (var libro in libros)
            {
                Console.WriteLine(libro);
            }
        }
    }
}
