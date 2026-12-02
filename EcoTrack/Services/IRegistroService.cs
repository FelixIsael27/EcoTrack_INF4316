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

        /// <summary>Inicializa la base de datos si todavía no lo estaba (la lista lo llama en OnAppearing).</summary>
        Task InicializarAsync();

        // Crear
        Task AgregarAsync(RegistroEco registro);

        // Leer (siempre del usuario que tiene la sesión iniciada)
        Task<IReadOnlyList<RegistroEco>> ObtenerTodosAsync();
        Task<RegistroEco?> ObtenerPorIdAsync(CategoriaEco categoria, int id);

        // Editar y eliminar
        Task ActualizarAsync(RegistroEco registro);
        Task EliminarAsync(RegistroEco registro);
    }
}
