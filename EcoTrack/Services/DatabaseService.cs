using EcoTrack.Helpers;
using EcoTrack.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>
    /// Dueño de la conexión a SQLite. La base de datos se crea de forma "lazy": no al arrancar la app,
    /// sino la primera vez que alguien la necesita (la lista la pide en OnAppearing).
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private const string NombreArchivo = "ecotrack.db3";

        private readonly SemaphoreSlim _candado = new(1, 1);
        private SQLiteAsyncConnection? _db;

        public static string RutaBaseDeDatos => Path.Combine(FileSystem.AppDataDirectory, NombreArchivo);

        public async Task InicializarAsync() => await ObtenerAsync();

        public async Task<SQLiteAsyncConnection> ObtenerAsync()
        {
            if (_db is not null)
                return _db;

            // El candado evita que dos pantallas creen la base de datos a la vez
            await _candado.WaitAsync();
            try
            {
                if (_db is null)
                {
                    var db = new SQLiteAsyncConnection(
                        RutaBaseDeDatos,
                        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                    // Una tabla por entidad (si ya existen, no se tocan los datos)
                    await db.CreateTableAsync<Usuario>();
                    await db.CreateTableAsync<ActividadTransporte>();
                    await db.CreateTableAsync<ConsumoElectrico>();
                    await db.CreateTableAsync<RegistroReciclaje>();
                    await db.CreateTableAsync<ConsumoAgua>();
                    await db.CreateTableAsync<Logro>();

                    await SembrarUsuarioDemoAsync(db);
                    _db = db;
                }
            }
            finally
            {
                _candado.Release();
            }

            return _db;
        }

        /// <summary>Si la base de datos está vacía, crea un usuario de ejemplo para poder probar la app.</summary>
        private static async Task SembrarUsuarioDemoAsync(SQLiteAsyncConnection db)
        {
            if (await db.Table<Usuario>().CountAsync() > 0)
                return;

            var (hash, sal) = await Task.Run(() => Contrasenas.Crear("Eco2026!"));
            await db.InsertAsync(new Usuario
            {
                Nombre = "Admin",
                Correo = "admin@ecotrack.com",
                ClaveHash = hash,
                Sal = sal
            });
        }
    }
}
