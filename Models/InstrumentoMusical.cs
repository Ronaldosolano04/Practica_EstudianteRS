using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_Estudiante.Models
{
    public class InstrumentoMusical
    {
        // Encapsulación
        public string Nombre { get; private set; }

        public InstrumentoMusical(string nombre)
        {
            Nombre = nombre;
        }

        // Polimorfismo
        public virtual void Tocar()
        {
            Console.WriteLine("El instrumento está siendo tocado.");
        }
    }


}
