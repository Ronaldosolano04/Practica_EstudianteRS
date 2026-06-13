using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_Estudiante.Models
{
    public class Guitarra : InstrumentoMusical
    {
        public int NumeroCuerdas { get; private set; }

        public Guitarra(int numeroCuerdas) : base("Guitarra")
        {
            NumeroCuerdas = numeroCuerdas;
        }

        public override void Tocar()
        {
            Console.WriteLine($"La {Nombre} está sonando con {NumeroCuerdas} cuerdas.");
        }
    }
}
