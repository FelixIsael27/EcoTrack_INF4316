using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>Se lanza cuando la base de datos rechaza un valor repetido en un campo único.</summary>
    public class ValorDuplicadoException : Exception
    {
        public ValorDuplicadoException(string mensaje, Exception? interna = null)
            : base(mensaje, interna) { }

        /// <summary>Indica si una excepción de SQLite es por violar una restricción UNIQUE.</summary>
        public static bool Es(SQLiteException ex) =>
            ex.Result == SQLite3.Result.Constraint
            || ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase);
    }
}
