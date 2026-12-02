using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>Permite que un ViewModel navegue sin depender del Shell.</summary>
    public interface INavegacionService
    {
        Task VolverAsync();

        /// <summary>Navega a una ruta del Shell.</summary>
        Task IrAAsync(string ruta);

        /// <summary>Después de iniciar sesión: activa el menú lateral y abre la pantalla principal.</summary>
        Task EntrarAlInicioAsync();

        /// <summary>Refresca el nombre que muestra la cabecera del menú lateral.</summary>
        void ActualizarCabecera();
    }
}
