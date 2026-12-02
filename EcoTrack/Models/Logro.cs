using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EcoTrack.Models
{
    /// <summary>Un logro (insignia) que un usuario ya desbloqueó.</summary>
    [Table("Logros")]
    public class Logro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UsuarioId { get; set; }

        public string Codigo { get; set; } = string.Empty;
        public DateTime Desbloqueado { get; set; } = DateTime.Now;

        /// <summary>Usuario + código: un logro se gana una sola vez.</summary>
        [Unique]
        public string Clave { get; set; } = string.Empty;
    }
}
