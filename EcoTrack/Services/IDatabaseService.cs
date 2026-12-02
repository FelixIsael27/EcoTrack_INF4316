using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    public interface IDatabaseService
    {
        /// <summary>Crea la conexión y las tablas la primera vez que se necesita (inicialización lazy).</summary>
        Task InicializarAsync();

        /// <summary>Devuelve la conexión, inicializando la base de datos si todavía no lo estaba.</summary>
        Task<SQLiteAsyncConnection> ObtenerAsync();
    }
}
