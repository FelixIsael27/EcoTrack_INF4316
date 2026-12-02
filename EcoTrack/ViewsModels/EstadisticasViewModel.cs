using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Helpers;
using EcoTrack.Models;
using EcoTrack.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace EcoTrack.ViewsModels
{
    /// <summary>
    /// Pantalla «Estadísticas»: resumen del CO₂ evitado por período (semana, mes o todo),
    /// gráfico de barras, reparto por categoría y equivalencias ambientales.
    /// </summary>
    public partial class EstadisticasViewModel : ObservableObject
    {
        private readonly IRegistroService _registros;
        private IReadOnlyList<RegistroEco> _todos = Array.Empty<RegistroEco>();

        public EstadisticasViewModel(IRegistroService registros) => _registros = registros;

        /// <summary>La pantalla dibuja este objeto en un GraphicsView.</summary>
        public GraficoBarrasDrawable Grafico { get; } = new();

        /// <summary>Se dispara cuando el gráfico tiene datos nuevos y hay que redibujarlo.</summary>
        public event Action? GraficoActualizado;

        public ObservableCollection<BarraCategoria> Categorias { get; } = new();

        // ───────────── Período elegido ─────────────

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EsSemana))]
        [NotifyPropertyChangedFor(nameof(EsMes))]
        [NotifyPropertyChangedFor(nameof(EsTodo))]
        private PeriodoEstadistica _periodo = PeriodoEstadistica.Semana;

        public bool EsSemana => Periodo == PeriodoEstadistica.Semana;
        public bool EsMes => Periodo == PeriodoEstadistica.Mes;
        public bool EsTodo => Periodo == PeriodoEstadistica.Todo;

        // ───────────── Lo que muestra la pantalla ─────────────

        [ObservableProperty] private string _subtituloTexto = string.Empty;
        [ObservableProperty] private string _totalTexto = "0";
        [ObservableProperty] private string _variacionTexto = string.Empty;
        [ObservableProperty] private string _registrosTexto = string.Empty;
        [ObservableProperty] private string _promedioTexto = "—";
        [ObservableProperty] private string _mejorDiaTexto = "—";
        [ObservableProperty] private string _kmAutoTexto = "0 km";
        [ObservableProperty] private string _arbolTexto = "0 días";
        [ObservableProperty] private string _celularTexto = "0 cargas";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(SinDatos))]
        private bool _hayDatos;

        public bool SinDatos => !HayDatos;

        // ───────────── Comandos ─────────────

        /// <summary>Lee los registros del usuario y calcula todo. La pantalla lo llama al aparecer.</summary>
        [RelayCommand]
        private async Task CargarAsync()
        {
            _todos = await _registros.ObtenerTodosAsync();
            Calcular();
        }

        [RelayCommand]
        private void CambiarPeriodo(string clave)
        {
            if (!Enum.TryParse<PeriodoEstadistica>(clave, out var nuevo) || nuevo == Periodo)
                return;

            Periodo = nuevo;
            Calcular();
        }

        // ───────────── Cálculo ─────────────

        private void Calcular()
        {
            var resumen = Analitica.Estadisticas(_todos, Periodo, DateTime.Today);

            SubtituloTexto = Periodo switch
            {
                PeriodoEstadistica.Semana => "Últimos 7 días",
                PeriodoEstadistica.Mes => "Últimos 30 días",
                _ => "Todo tu historial"
            };

            HayDatos = resumen.Registros > 0;
            TotalTexto = Formato.Co2(resumen.TotalKg);
            RegistrosTexto = $"{resumen.Registros} {(resumen.Registros == 1 ? "actividad" : "actividades")}";
            PromedioTexto = resumen.Registros == 0 ? "—" : $"{Formato.Co2(resumen.PromedioPorDiaActivo)} kg";
            MejorDiaTexto = resumen.MejorDia is { } dia
                ? $"{Formato.FechaRelativa(dia)} · {Formato.Co2(resumen.MejorDiaKg)} kg"
                : "—";

            // Comparación con el período anterior de la misma duración
            if (resumen.VariacionPorcentual is { } variacion)
            {
                VariacionTexto = variacion switch
                {
                    > 0 => $"▲ {Math.Round(variacion)} % más que el período anterior",
                    < 0 => $"▼ {Math.Round(Math.Abs(variacion))} % menos que el período anterior",
                    _ => "Igual que el período anterior"
                };
            }
            else
            {
                VariacionTexto = Periodo == PeriodoEstadistica.Todo
                    ? "Suma de todos tus registros"
                    : "Sin datos del período anterior para comparar";
            }

            // Equivalencias ambientales (aproximadas)
            var equivalencias = Analitica.Equivaler(resumen.TotalKg);
            KmAutoTexto = $"{Math.Round(equivalencias.KmEnAuto):0} km";
            ArbolTexto = $"{Math.Round(equivalencias.DiasDeArbol):0} días";
            CelularTexto = $"{Math.Round(equivalencias.CargasDeCelular):0} cargas";

            Categorias.Clear();
            foreach (var barra in resumen.Categorias)
                Categorias.Add(barra);

            Grafico.Puntos = resumen.Serie;
            GraficoActualizado?.Invoke();
        }
    }
}
