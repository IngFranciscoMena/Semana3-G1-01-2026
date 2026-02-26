using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasosDeUso
{
    internal class Program
    {

        class Estudiante
        {
            // propiedades 

            public string nombre;
            public int edad;
            public double calificacion;

            // sobrecarga del metodo ToString

            public override string ToString()
            {
                return $"Nombre: {nombre}\nEdad: {edad}\nCalificacion: {calificacion}";
            }
        }


        static void Main(string[] args)
        {

        }

        static void Caso1()
        {
            // inicializar el ArrayList
            ArrayList estudiantes = new ArrayList();


            // creamos 2 objetos estudiantes
            var estudiante1 = new Estudiante();
            var estudiante2 = new Estudiante();

            // asignarle valores a las propiedades de los objetos
            estudiante1.nombre = "Juan Ramirez";
            estudiante1.edad = 18;
            estudiante1.calificacion = 8;

            estudiante2.nombre = "Maria Menjivar";
            estudiante2.edad = 17;
            estudiante2.calificacion = 8.5;

            estudiante2.nombre = "Jonathan Monge";
            estudiante2.edad = 18;
            estudiante2.calificacion = 9.5;

            // ocupar el ArrayList para almacenar los estudiantes
            estudiantes.Add(estudiante1);
            estudiantes.Add(estudiante2);

            // filtrar por el nombre de Juan

            string filtro = "J";

            // ArrayList para almacenar los estudiantes filtrados
            ArrayList estudiantesFiltro = new ArrayList();

            foreach (Estudiante estudiante in estudiantes)
            {
                // un estructura de control
                if (estudiante.nombre.StartsWith(filtro)) 
                { 
                    estudiantesFiltro.Add(estudiante);
                }   
            }

            foreach (Estudiante estudiante in estudiantesFiltro)
            {
                Console.WriteLine(estudiante);
            }
        }
    
        static void Caso2()
        {
            /***
             * youtube
             * facebook
             * instagram 
             * whatsap web 
             * 
             * yo me encuentro en whatsapp web
             * 
             * colas -> Dequee() = youtube FIFO First In First Out
             * 
             * pila -> Pop() = instagram LIFO Last Int First Out
             * Debo ejecutar el metodo Pop hasta llegar a youtube
             */

            // Cuantas estructuras de pilas necesito

            HistorialNavegacion navegador = new HistorialNavegacion();

            navegador.Visitar("facebook.com");
            navegador.Visitar("youtube.com");
            navegador.Visitar("instagram.com");

            // retroceder a facebook
            navegador.Atras();
            navegador.Atras();

            // avanzar a youtube
            navegador.Adelante();

        }

        static void Caso3()
        {
            Queue<string> pacientes = new Queue<string>();

            pacientes.Enqueue("Maria"); // 1°
            pacientes.Enqueue("Jose");
            pacientes.Enqueue("Carlos");
            pacientes.Enqueue("Fatima"); // n

            int cntr = pacientes.Count();

            for (int i = 0; i < cntr; i++) 
            {
                Console.WriteLine("Se atendio al paciente: " + pacientes.Dequeue());
            }

            Console.WriteLine("N° de pacientes restantes: " + pacientes.Count);

        }

        class HistorialNavegacion
        {

            // PROPIEDADES O ATRIBUTOS

            // 1° haciaAtras
            Stack<string> navegacionAtras = new Stack<string>(); // LIFO - Last In Firs Out

            // 2° haciaAdelante
            Stack<string> navegacionAdelante = new Stack<string>(); // LIFO - Last In Firs Out

            string paginaActual = "";

            // facebook -> youtube : facebook debe ser la pagina anterior

            // METODOS, ACCIONES O COMPORTAMIENTOS
            public void Visitar(string url)
            {
                // validación
                if (string.IsNullOrEmpty(url))
                {
                    Console.WriteLine("La url no puede estar vacia");
                    return;
                }

                // verificación
                if (!string.IsNullOrEmpty(paginaActual))
                {
                    navegacionAtras.Push(paginaActual); // url, paginaActual
                }

                paginaActual = url;

                // limpiar la navegacionAdelante
                navegacionAdelante.Clear();
            }

            public void Atras()
            {
                // verificación
                if (navegacionAtras.Count > 0)
                {
                    // facebook -> youtube
                    navegacionAdelante.Push(paginaActual);
                    paginaActual = navegacionAtras.Pop();

                    Console.WriteLine("Retrocediendo hacia: " + paginaActual);
                }
                else
                {
                    Console.WriteLine("No existen páginas para navegar");
                }
            }

            public void Adelante()
            {
                // verificación
                if (navegacionAdelante.Count > 0)
                {
                    // facebook -> youtube
                    navegacionAtras.Push(paginaActual);
                    paginaActual = navegacionAdelante.Pop();

                    Console.WriteLine("Avanzando hacia: " + paginaActual);
                }
                else
                {
                    Console.WriteLine("No existen páginas para navegar");
                }
            }
        }
    }
}
