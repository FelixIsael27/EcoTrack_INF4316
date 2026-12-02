using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Models;
using EcoTrack.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.ViewsModels
{
    /// <summary>Pantalla «Logros»: las insignias del catálogo, con su progreso o su fecha de desbloqueo.</summary>
    public partial class LogrosViewModel : ObservableObject
    {
        private readonly ILogroService _logros;

        public LogrosViewModel(ILogroService logros) => _logros = logros;

        public ObservableCollection<LogroEstado> Logros { get; } = new();

        [ObservableProperty] private string _resumen = string.Empty;
        [ObservableProperty] private double _progresoGeneral;

        [RelayCommand]
        private async Task CargarAsync()
        {
            // Primero se desbloquea lo que el usuario ya haya cumplido, luego se muestra el estado
            await _logros.EvaluarAsync();
            var estados = await _logros.ObtenerEstadoAsync();

            Logros.Clear();
            foreach (var estado in estados.OrderByDescending(e => e.EstaDesbloqueado).ThenByDescending(e => e.Porcentaje))
                Logros.Add(estado);

            var desbloqueados = estados.Count(e => e.EstaDesbloqueado);
            Resumen = $"{desbloqueados} de {estados.Count} logros desbloqueados";
            ProgresoGeneral = estados.Count == 0 ? 0 : (double)desbloqueados / estados.Count;
        }
    }
}
