using EcoTrack.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace EcoTrack.Helpers
{
    /// <summary>
    /// Lo que se muestra de un registro en una fila de la lista (ya formateado).
    /// Las filas del listado además traen sus acciones: tocar para editar y eliminar.
    /// </summary>
    public record RegistroVista(
        int Id,
        CategoriaEco Categoria,
        string Titulo,
        string Subtitulo,
        string Impacto,
        string Icono,
        Color ColorCategoria,
        ICommand? EditarCommand = null,
        ICommand? EliminarCommand = null)
    {
        public static RegistroVista Desde(RegistroEco r) => new(
            Id: r.Id,
            Categoria: r.Categoria,
            Titulo: r.Descripcion,
            Subtitulo: $"{Formato.FechaRelativa(r.Fecha)} · {Formato.Numero(r.Cantidad)} {r.Unidad} · {r.Tipo}"
                       + (string.IsNullOrEmpty(r.FotoPath) ? "" : " · con foto"),
            Impacto: $"−{Formato.Co2(r.CO2EvitadoKg)} kg",
            Icono: CategoriaUi.Icono(r.Categoria),
            ColorCategoria: CategoriaUi.ColorDe(r.Categoria));
    }
}
