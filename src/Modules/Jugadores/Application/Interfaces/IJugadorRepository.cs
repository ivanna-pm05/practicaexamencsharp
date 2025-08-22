using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using practicaexamencsharp.src.Modules.Jugadores.Domain.Entities;

namespace practicaexamencsharp.src.Modules.Jugadores.Application.Interfaces
{
    public interface IJugadorRepository
    {
        Task<Jugador?> GetByIdAsync();
        Task<IEnumerable<Jugador>> GetAllAsync();
        void Add(Jugador jugador);
        void Update(Jugador jugador);
        void Remove(Jugador jugador);
        Task SaveChangesAsync();
    }
}