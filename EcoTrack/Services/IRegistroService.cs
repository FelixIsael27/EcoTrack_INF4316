using System;
using System.Collections.Generic;
using System.Text;
using EcoTrack.Models;

namespace EcoTrack.Services
{
    public interface IRegistroService
    {
        /// <summary>Se dispara cuando se agrega, edita o elimina un registro, para que las pantallas se refresquen.</summary>
        event Action? RegistrosCambiaron;

        // Crear
        void Agregar(RegistroEco registro);

        // Leer
        IReadOnlyList<RegistroEco> ObtenerTodos();
        IReadOnlyList<RegistroEco> ObtenerPorCategoria(CategoriaEco categoria);
        RegistroEco? ObtenerPorId(Guid id);

        // Editar y eliminar
        void Actualizar(RegistroEco registro);
        bool Eliminar(Guid id);
    }
}
