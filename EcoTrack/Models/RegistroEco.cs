using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EcoTrack.Models
{
    /// <summary>Las cuatro categorías de actividades que maneja EcoTrack.</summary>
    public enum CategoriaEco
    {
        Transporte,
        Energia,
        Residuos,
        Agua
    }

    /// <summary>
    /// Clase base de las cuatro entidades. Sus propiedades públicas se convierten en columnas
    /// de la tabla de cada entidad; las propiedades marcadas con [Ignore] solo se calculan, no se guardan.
    /// </summary>
    public abstract class RegistroEco
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>Dueño del registro: cada usuario ve solo lo suyo.</summary>
        [Indexed]
        public int UsuarioId { get; set; }

        public DateTime CreadoEn { get; set; } = DateTime.Now;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Today;
        public string? Nota { get; set; }
        public string? FotoPath { get; set; }

        /// <summary>
        /// Campo único: usuario + fecha + descripción. Impide registrar dos veces la misma
        /// actividad el mismo día (en la misma categoría).
        /// </summary>
        [Unique]
        public string ClaveUnica { get; set; } = string.Empty;

        public void ActualizarClaveUnica() =>
            ClaveUnica = $"{UsuarioId}|{Fecha:yyyyMMdd}|{Descripcion.Trim().ToLowerInvariant()}";

        // ───── Propiedades calculadas: no se guardan en la base de datos ─────

        [Ignore] public abstract CategoriaEco Categoria { get; }
        [Ignore] public abstract string Tipo { get; }
        [Ignore] public abstract double Cantidad { get; }
        [Ignore] public abstract string Unidad { get; }
        [Ignore] public abstract double CO2EvitadoKg { get; }
    }
}
