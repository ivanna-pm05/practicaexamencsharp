using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using practicaexamencsharp.src.Modules.Jugadores.Domain.Entities;

namespace practicaexamencsharp.src.Modules.Jugadores.Application.Interfaces
{
    public interface IJugadorService
    {
        Task RegistarJugadorAsync(string nombre, string apellido, int edad, int dorsal, string posicion, string pais);
        Task EditarJugadorAsync(int id, string nombre, string apellido, int edad, int dorsal, string posicion, string pais);
        Task EliminarJugadorAsync(int id);
        Task<Jugador?> ObtenerJugadorPorIdAsync(int id);
        Task<IEnumerable<Jugador>> ConsultarJugadoresAsync();
    }
}