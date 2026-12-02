using EcoTrack.Helpers;
using EcoTrack.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    public class LogroService : ILogroService
    {
        private readonly IDatabaseService _bd;
        private readonly IRegistroService _registros;
        private readonly IAuthService _auth;

        public LogroService(IDatabaseService bd, IRegistroService registros, IAuthService auth)
        {
            _bd = bd;
            _registros = registros;
            _auth = auth;
        }

        public async Task<IReadOnlyList<LogroEstado>> ObtenerEstadoAsync()
        {
            if (_auth.UsuarioActual is not { } usuario)
                return Array.Empty<LogroEstado>();

            var usuarioId = usuario.Id;
            var db = await _bd.ObtenerAsync();
            var registros = await _registros.ObtenerTodosAsync();
            var contexto = Analitica.CrearContexto(registros, usuario.MetaSemanalKg);

            var ganados = await db.Table<Logro>().Where(l => l.UsuarioId == usuarioId).ToListAsync();

            return CatalogoLogros.Todos
                .Select(d => new LogroEstado(
                    d,
                    d.Progreso(contexto),
                    ganados.FirstOrDefault(l => l.Codigo == d.Codigo)?.Desbloqueado))
                .ToList();
        }

        public async Task<IReadOnlyList<DefinicionLogro>> EvaluarAsync()
        {
            if (_auth.UsuarioActual is not { } usuario)
                return Array.Empty<DefinicionLogro>();

            var estados = await ObtenerEstadoAsync();
            var db = await _bd.ObtenerAsync();
            var nuevos = new List<DefinicionLogro>();

            foreach (var estado in estados.Where(e => !e.EstaDesbloqueado && e.Progreso >= e.Definicion.Objetivo))
            {
                try
                {
                    await db.InsertAsync(new Logro
                    {
                        UsuarioId = usuario.Id,
                        Codigo = estado.Definicion.Codigo,
                        Clave = $"{usuario.Id}|{estado.Definicion.Codigo}"
                    });
                    nuevos.Add(estado.Definicion);
                }
                catch (SQLiteException ex) when (ValorDuplicadoException.Es(ex))
                {
                    // Ya estaba desbloqueado: la clave única lo impide, no hay nada que hacer
                }
            }

            return nuevos;
        }
    }
}
