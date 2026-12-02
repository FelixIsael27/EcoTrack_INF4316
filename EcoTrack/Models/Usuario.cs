using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EcoTrack.Models
{
    /// <summary>Cuenta de usuario. La contraseña nunca se guarda: solo su hash y la sal.</summary>
    [Table("Usuarios")]
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        /// <summary>Correo en minúsculas. Campo único: no puede haber dos cuentas con el mismo correo.</summary>
        [Unique, MaxLength(120)]
        public string Correo { get; set; } = string.Empty;

        public string ClaveHash { get; set; } = string.Empty;
        public string Sal { get; set; } = string.Empty;

        /// <summary>Meta semanal de CO₂ evitado, en kg.</summary>
        public double MetaSemanalKg { get; set; } = 5;

        public DateTime CreadoEn { get; set; } = DateTime.Now;
    }
}
