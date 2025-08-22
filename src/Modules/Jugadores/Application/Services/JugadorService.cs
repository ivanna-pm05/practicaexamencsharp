using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using practicaexamencsharp.src.Modules.Jugadores.Application.Interfaces;

namespace practicaexamencsharp.src.Modules.Jugadores.Application.Services
{
    public class JugadorService : IJugadorService
    {
        private readonly IJugadorRepository _jugadorRepo;
        public JugadorService(IJugadorRepository jugadorRepo)
        {
            _jugadorRepo = jugadorRepo;
        }
    }
}