using System;
using System.Collections.Generic;
using System.Text;
using EcoTrack.Models;

namespace EcoTrack.Services
{
    /// <summary>Guarda los registros solo en memoria: se pierden al cerrar la app.</summary>
    public class RegistroService : IRegistroService
    {
        private readonly List<RegistroEco> _registros = new();

        public event Action? RegistrosCambiaron;

        // ───── Crear ─────

        public void Agregar(RegistroEco registro)
        {
            ArgumentNullException.ThrowIfNull(registro);
            _registros.Add(registro);
            RegistrosCambiaron?.Invoke();
        }

        // ───── Leer ─────

        public IReadOnlyList<RegistroEco> ObtenerTodos() =>
            _registros
                .OrderByDescending(r => r.Fecha)
                .ThenByDescending(r => r.CreadoEn)
                .ToList();

        public IReadOnlyList<RegistroEco> ObtenerPorCategoria(CategoriaEco categoria) =>
            ObtenerTodos().Where(r => r.Categoria == categoria).ToList();

        public RegistroEco? ObtenerPorId(Guid id) =>
            _registros.FirstOrDefault(r => r.Id == id);

        // ───── Editar y eliminar ─────

        /// <summary>Reemplaza el registro que tiene el mismo Id.</summary>
        public void Actualizar(RegistroEco registro)
        {
            ArgumentNullException.ThrowIfNull(registro);

            var indice = _registros.FindIndex(r => r.Id == registro.Id);
            if (indice < 0)
                return;

            _registros[indice] = registro;
            RegistrosCambiaron?.Invoke();
        }

        public bool Eliminar(Guid id)
        {
            var eliminado = _registros.RemoveAll(r => r.Id == id) > 0;
            if (eliminado)
                RegistrosCambiaron?.Invoke();

            return eliminado;
        }
    }
}
