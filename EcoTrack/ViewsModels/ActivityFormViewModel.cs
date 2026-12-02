using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Models;
using EcoTrack.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.ViewsModels
{
    /// <summary>
    /// ViewModel de la pantalla del formulario. Guarda los cuatro formularios (uno por entidad),
    /// muestra el de la categoría elegida y decide si la pantalla abre en modo "crear nuevo"
    /// o en modo "editar" (cuando llega el Id de un registro por la ruta).
    /// </summary>
    public partial class ActivityFormViewModel : ObservableObject, IQueryAttributable
    {
        private readonly Dictionary<CategoriaEco, FormularioViewModelBase> _formularios;
        private readonly IRegistroService _registros;
        private readonly INavegacionService _navegacion;

        public ActivityFormViewModel(
            TransporteViewModel transporte,
            EnergiaViewModel energia,
            ReciclajeViewModel reciclaje,
            AguaViewModel agua,
            IRegistroService registros,
            INavegacionService navegacion)
        {
            _registros = registros;
            _navegacion = navegacion;
            _formularios = new Dictionary<CategoriaEco, FormularioViewModelBase>
            {
                [CategoriaEco.Transporte] = transporte,
                [CategoriaEco.Energia] = energia,
                [CategoriaEco.Residuos] = reciclaje,
                [CategoriaEco.Agua] = agua
            };

            Actual = transporte;   // sin Id en la ruta, se abre en modo "crear nuevo", vacío
        }

        /// <summary>Formulario que se está mostrando (el de la categoría elegida).</summary>
        [ObservableProperty] private FormularioViewModelBase _actual = null!;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EsTransporte))]
        [NotifyPropertyChangedFor(nameof(EsEnergia))]
        [NotifyPropertyChangedFor(nameof(EsResiduos))]
        [NotifyPropertyChangedFor(nameof(EsAgua))]
        private CategoriaEco _categoria = CategoriaEco.Transporte;

        public bool EsTransporte => Categoria == CategoriaEco.Transporte;
        public bool EsEnergia => Categoria == CategoriaEco.Energia;
        public bool EsResiduos => Categoria == CategoriaEco.Residuos;
        public bool EsAgua => Categoria == CategoriaEco.Agua;

        /// <summary>Shell llama a este método cuando la ruta trae parámetros: formulario?categoria=...id=...</summary>
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("categoria", out var c)
                && Enum.TryParse<CategoriaEco>(c?.ToString(), out var categoria)
                && query.TryGetValue("id", out var i)
                && int.TryParse(i?.ToString(), out var id))
            {
                _ = CargarParaEdicionAsync(categoria, id);
            }
        }

        private async Task CargarParaEdicionAsync(CategoriaEco categoria, int id)
        {
            try
            {
                var registro = await _registros.ObtenerPorIdAsync(categoria, id);
                if (registro is null)
                    return;

                var formulario = _formularios[categoria];

                Categoria = categoria;
                Actual = formulario;                      // primero se muestra el formulario de su categoría...
                formulario.CargarParaEdicion(registro);   // ...y después se cargan los datos del registro
            }
            catch (Exception)
            {
                // Si no se puede leer el registro, la pantalla queda como un formulario nuevo
            }
        }

        [RelayCommand]
        private void SeleccionarCategoria(string clave)
        {
            // Un registro existente no puede cambiar de categoría
            if (Actual.EsEdicion)
                return;

            if (!Enum.TryParse<CategoriaEco>(clave, out var nueva) || nueva == Categoria)
                return;

            var anterior = Actual;
            var siguiente = _formularios[nueva];

            // El formulario de destino empieza limpio, pero conserva lo común:
            // descripción, fecha, nota y foto.
            siguiente.Limpiar();
            siguiente.ConservarDatosComunesDe(anterior);

            Categoria = nueva;
            Actual = siguiente;
        }

        [RelayCommand]
        private Task CerrarAsync() => _navegacion.VolverAsync();
    }
}
