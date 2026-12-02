using EcoTrack.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    public interface IAuthService
    {
        Usuario? UsuarioActual { get; }
        bool EstaAutenticado { get; }
        string NombreUsuario { get; }

        /// <summary>Crea una cuenta y la deja con la sesión iniciada. Lanza ValorDuplicadoException si el correo ya existe.</summary>
        Task<Usuario> RegistrarAsync(string nombre, string correo, string clave);

        Task<bool> IniciarSesionAsync(string correo, string clave, bool recordar);

        /// <summary>Si el usuario pidió mantener la sesión, la recupera al abrir la app.</summary>
        Task<bool> RestaurarSesionAsync();

        Task ActualizarPerfilAsync(string nombre, double metaSemanalKg);

        /// <summary>Devuelve false si la contraseña actual no es correcta.</summary>
        Task<bool> CambiarClaveAsync(string claveActual, string claveNueva);

        void CerrarSesion();
    }
}
