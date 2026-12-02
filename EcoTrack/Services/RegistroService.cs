using EcoTrack.Helpers;
using EcoTrack.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>Registros guardados en SQLite con SQLiteAsyncConnection. Todos los métodos son asíncronos.</summary>
    public class RegistroService : IRegistroService
    {
        private readonly IDatabaseService _bd;
        private readonly IAuthService _auth;

        public RegistroService(IDatabaseService bd, IAuthService auth)
        {
            _bd = bd;
            _auth = auth;
        }

        public event Action? RegistrosCambiaron;

        private int UsuarioId => _auth.UsuarioActual?.Id ?? 0;

        public Task InicializarAsync() => _bd.InicializarAsync();

        // ───── Crear ─────

        public async Task AgregarAsync(RegistroEco registro)
        {
            ArgumentNullException.ThrowIfNull(registro);
            var db = await _bd.ObtenerAsync();

            registro.UsuarioId = UsuarioId;
            registro.ActualizarClaveUnica();

            try
            {
                await db.InsertAsync(registro);
            }
            catch (SQLiteException ex) when (ValorDuplicadoException.Es(ex))
            {
                throw new ValorDuplicadoException(MensajeDuplicado(registro), ex);
            }

            RegistrosCambiaron?.Invoke();
        }

        // ───── Leer ─────

        public async Task<IReadOnlyList<RegistroEco>> ObtenerTodosAsync()
        {
            var db = await _bd.ObtenerAsync();
            var usuarioId = UsuarioId;
            var todos = new List<RegistroEco>();

            // Cada entidad vive en su propia tabla: se leen las cuatro y se juntan
            todos.AddRange(await db.Table<ActividadTransporte>().Where(r => r.UsuarioId == usuarioId).ToListAsync());
            todos.AddRange(await db.Table<ConsumoElectrico>().Where(r => r.UsuarioId == usuarioId).ToListAsync());
            todos.AddRange(await db.Table<RegistroReciclaje>().Where(r => r.UsuarioId == usuarioId).ToListAsync());
            todos.AddRange(await db.Table<ConsumoAgua>().Where(r => r.UsuarioId == usuarioId).ToListAsync());

            return todos
                .OrderByDescending(r => r.Fecha)
                .ThenByDescending(r => r.CreadoEn)
                .ToList();
        }

        public async Task<RegistroEco?> ObtenerPorIdAsync(CategoriaEco categoria, int id)
        {
            var db = await _bd.ObtenerAsync();
            var usuarioId = UsuarioId;

            switch (categoria)
            {
                case CategoriaEco.Transporte:
                    return await db.Table<ActividadTransporte>().Where(r => r.Id == id && r.UsuarioId == usuarioId).FirstOrDefaultAsync();
                case CategoriaEco.Energia:
                    return await db.Table<ConsumoElectrico>().Where(r => r.Id == id && r.UsuarioId == usuarioId).FirstOrDefaultAsync();
                case CategoriaEco.Residuos:
                    return await db.Table<RegistroReciclaje>().Where(r => r.Id == id && r.UsuarioId == usuarioId).FirstOrDefaultAsync();
                default:
                    return await db.Table<ConsumoAgua>().Where(r => r.Id == id && r.UsuarioId == usuarioId).FirstOrDefaultAsync();
            }
        }

        // ───── Editar y eliminar ─────

        public async Task ActualizarAsync(RegistroEco registro)
        {
            ArgumentNullException.ThrowIfNull(registro);
            var db = await _bd.ObtenerAsync();

            registro.ActualizarClaveUnica();

            try
            {
                await db.UpdateAsync(registro);
            }
            catch (SQLiteException ex) when (ValorDuplicadoException.Es(ex))
            {
                throw new ValorDuplicadoException(MensajeDuplicado(registro), ex);
            }

            RegistrosCambiaron?.Invoke();
        }

        public async Task EliminarAsync(RegistroEco registro)
        {
            ArgumentNullException.ThrowIfNull(registro);
            var db = await _bd.ObtenerAsync();

            await db.DeleteAsync(registro);
            RegistrosCambiaron?.Invoke();
        }

        private static string MensajeDuplicado(RegistroEco registro) =>
            $"Ya registraste «{registro.Descripcion.Trim()}» el {registro.Fecha:dd/MM/yyyy} en {CategoriaUi.Nombre(registro.Categoria)}. " +
            "Cambia el nombre o la fecha.";
    }
}
