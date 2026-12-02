using EcoTrack.Helpers;
using EcoTrack.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>Usuarios guardados en SQLite, con contraseñas protegidas por hash y sal.</summary>
    public class AuthService : IAuthService
    {
        private const string ClaveSesion = "sesion_usuario_id";

        private readonly IDatabaseService _bd;

        public AuthService(IDatabaseService bd) => _bd = bd;

        public Usuario? UsuarioActual { get; private set; }
        public bool EstaAutenticado => UsuarioActual is not null;
        public string NombreUsuario => UsuarioActual?.Nombre ?? string.Empty;

        private static string Normalizar(string correo) => correo.Trim().ToLowerInvariant();

        public async Task<Usuario> RegistrarAsync(string nombre, string correo, string clave)
        {
            var db = await _bd.ObtenerAsync();
            var (hash, sal) = await Task.Run(() => Contrasenas.Crear(clave));

            var usuario = new Usuario
            {
                Nombre = nombre.Trim(),
                Correo = Normalizar(correo),
                ClaveHash = hash,
                Sal = sal
            };

            try
            {
                await db.InsertAsync(usuario);   // asigna usuario.Id automáticamente
            }
            catch (SQLiteException ex) when (ValorDuplicadoException.Es(ex))
            {
                throw new ValorDuplicadoException("Ya existe una cuenta con ese correo. Inicia sesión o usa otro correo.", ex);
            }

            UsuarioActual = usuario;
            Preferences.Default.Set(ClaveSesion, usuario.Id);
            return usuario;
        }

        public async Task<bool> IniciarSesionAsync(string correo, string clave, bool recordar)
        {
            var db = await _bd.ObtenerAsync();
            var normal = Normalizar(correo);

            var usuario = await db.Table<Usuario>().Where(u => u.Correo == normal).FirstOrDefaultAsync();
            if (usuario is null)
                return false;

            var correcta = await Task.Run(() => Contrasenas.Verificar(clave, usuario.ClaveHash, usuario.Sal));
            if (!correcta)
                return false;

            UsuarioActual = usuario;

            if (recordar)
                Preferences.Default.Set(ClaveSesion, usuario.Id);
            else
                Preferences.Default.Remove(ClaveSesion);

            return true;
        }

        public async Task<bool> RestaurarSesionAsync()
        {
            if (UsuarioActual is not null)
                return true;

            var id = Preferences.Default.Get(ClaveSesion, 0);
            if (id == 0)
                return false;

            var db = await _bd.ObtenerAsync();
            UsuarioActual = await db.FindAsync<Usuario>(id);

            if (UsuarioActual is null)
                Preferences.Default.Remove(ClaveSesion);

            return UsuarioActual is not null;
        }

        public async Task ActualizarPerfilAsync(string nombre, double metaSemanalKg)
        {
            if (UsuarioActual is null)
                return;

            var db = await _bd.ObtenerAsync();
            UsuarioActual.Nombre = nombre.Trim();
            UsuarioActual.MetaSemanalKg = metaSemanalKg;
            await db.UpdateAsync(UsuarioActual);
        }

        public async Task<bool> CambiarClaveAsync(string claveActual, string claveNueva)
        {
            if (UsuarioActual is null)
                return false;

            var correcta = await Task.Run(() =>
                Contrasenas.Verificar(claveActual, UsuarioActual.ClaveHash, UsuarioActual.Sal));
            if (!correcta)
                return false;

            var (hash, sal) = await Task.Run(() => Contrasenas.Crear(claveNueva));
            UsuarioActual.ClaveHash = hash;
            UsuarioActual.Sal = sal;

            var db = await _bd.ObtenerAsync();
            await db.UpdateAsync(UsuarioActual);
            return true;
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
            Preferences.Default.Remove(ClaveSesion);
        }
    }
}
