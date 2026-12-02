using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Models
{
    /// <summary>Datos que se calculan una vez para evaluar todos los logros.</summary>
    public record ContextoLogros(
        int Registros,
        double TotalCo2,
        int MejorRacha,
        int Categorias,
        double KmTransporte,
        double KgReciclados,
        double LitrosAgua,
        int SemanasMeta);

    /// <summary>Un logro del catálogo: qué es, cuánto hay que lograr y cómo se mide el avance.</summary>
    public record DefinicionLogro(
        string Codigo,
        string Titulo,
        string Descripcion,
        string Icono,
        double Objetivo,
        Func<ContextoLogros, double> Progreso);

    /// <summary>Un logro con el avance del usuario: bloqueado (con progreso) o desbloqueado (con fecha).</summary>
    public record LogroEstado(DefinicionLogro Definicion, double Progreso, DateTime? Desbloqueado)
    {
        public bool EstaDesbloqueado => Desbloqueado is not null;
        public double Porcentaje => Math.Clamp(Progreso / Definicion.Objetivo, 0, 1);
        public double Opacidad => EstaDesbloqueado ? 1 : 0.65;

        public string TextoProgreso => EstaDesbloqueado
            ? $"Desbloqueado el {Desbloqueado:dd/MM/yyyy}"
            : $"{Math.Min(Progreso, Definicion.Objetivo):0.#} / {Definicion.Objetivo:0.#}";
    }

    public static class CatalogoLogros
    {
        public static readonly IReadOnlyList<DefinicionLogro> Todos = new List<DefinicionLogro>
    {
        new("primer_paso", "Primer paso", "Registra tu primera actividad.", "🌱", 1, c => c.Registros),
        new("explorador", "Explorador", "Registra actividades en las 4 categorías.", "🧭", 4, c => c.Categorias),
        new("constante", "Constante", "Mantén una racha de 3 días seguidos.", "🔥", 3, c => c.MejorRacha),
        new("imparable", "Imparable", "Mantén una racha de 7 días seguidos.", "⚡", 7, c => c.MejorRacha),
        new("pedaleador", "Pedaleador", "Recorre 50 km en transporte limpio.", "🚴", 50, c => c.KmTransporte),
        new("reciclador", "Reciclador", "Recicla 20 kg de materiales.", "♻️", 20, c => c.KgReciclados),
        new("cuidador_agua", "Cuidador del agua", "Ahorra 500 litros de agua.", "💧", 500, c => c.LitrosAgua),
        new("meta_cumplida", "Meta cumplida", "Cumple tu meta semanal de CO₂.", "🎯", 1, c => c.SemanasMeta),
        new("aliado_clima", "Aliado del clima", "Evita 25 kg de CO₂ en total.", "🌍", 25, c => c.TotalCo2),
        new("heroe_clima", "Héroe del clima", "Evita 100 kg de CO₂ en total.", "🏆", 100, c => c.TotalCo2),
    };
    }
}
