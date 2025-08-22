using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace practicaexamencsharp.src.Modules.Jugadores.Domain.Entities
{
    public class Jugador
    {
        public int Id { get; set; }
        public string? Nombre { get; set; } = string.Empty;
        public string? Apellido { get; set; } = string.Empty;
        public int Edad { get; set; }
        public int Dorsal { get; set; }
        public string? Posicion { get; set; } 
        public string? Pais { get; set; }

    }
}