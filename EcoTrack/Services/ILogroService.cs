using EcoTrack.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    public interface ILogroService
    {
        /// <summary>Todos los logros del catálogo con el avance del usuario.</summary>
        Task<IReadOnlyList<LogroEstado>> ObtenerEstadoAsync();

        /// <summary>Desbloquea (y guarda) los logros que el usuario acaba de cumplir. Devuelve los nuevos.</summary>
        Task<IReadOnlyList<DefinicionLogro>> EvaluarAsync();
    }
}
