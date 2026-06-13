using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_Estudiante.Models
{
    public class Piano : InstrumentoMusical
    {
        public int NumeroTeclas { get; private set; }

        public Piano(int numeroTeclas) : base("Piano")
        {
            NumeroTeclas = numeroTeclas;
        }

        public override void Tocar()
        {
            Console.WriteLine($"El {Nombre} está sonando con {NumeroTeclas} teclas.");
        }
    }
}
