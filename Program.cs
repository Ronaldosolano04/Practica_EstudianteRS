using Practica_Estudiante.Models;

namespace Practica_Estudiante
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio 1: Clases y Objetos
            Libro libro1 = new Libro();
            libro1.Titulo = "Cien Años de Soledad";
            libro1.Autor = "Gabriel García Márquez";
            libro1.Paginas = 417;

            libro1.MostrarInformacion();

            Console.ReadKey();

            //Ejercicio 2: Herencia
            Estudiante estudiante1 = new Estudiante();
            estudiante1.Nombre = "Carlos";
            estudiante1.Edad = 20;
            estudiante1.Grado = "Ingeniería";
            estudiante1.MostrarInformacionEstudiante();
            Console.ReadKey();


            //Ejercicio 3: Polimorfismo y Encapsulamiento
            List<InstrumentoMusical> instrumentos = new List<InstrumentoMusical>
        {
            new Guitarra(6),
            new Piano(88)
        };

            foreach (var instrumento in instrumentos)
            {
                instrumento.Tocar();
            }

            Console.ReadKey();

        }
    }
}
