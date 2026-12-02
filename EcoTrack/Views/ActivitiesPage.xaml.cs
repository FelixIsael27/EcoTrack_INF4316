using CommunityToolkit.Mvvm.Input;
using EcoTrack.Helpers;
using EcoTrack.Models;
using EcoTrack.Services;

namespace EcoTrack.Views;

public partial class ActivitiesPage : ContentPage
{
    private readonly IRegistroService _registros;
    private readonly IDialogService _dialogos;
    private readonly Dictionary<string, Border> _chips;

    private string _filtro = "Todas";
    private string _texto = string.Empty;

    public ActivitiesPage(IRegistroService registros, IDialogService dialogos)
    {
        InitializeComponent();
        _registros = registros;
        _dialogos = dialogos;

        _chips = new Dictionary<string, Border>
        {
            ["Todas"] = ChipTodas,
            ["Transporte"] = ChipTransporte,
            ["Energia"] = ChipEnergia,
            ["Residuos"] = ChipResiduos,
            ["Agua"] = ChipAgua
        };

        // Si se agrega, edita o elimina un registro, la lista se actualiza sola.
        _registros.RegistrosCambiaron += () =>
            MainThread.BeginInvokeOnMainThread(async () => await RefrescarAsync());
    }

    // INICIALIZACIÓN LAZY: la base de datos se crea aquí, la primera vez que aparece la lista
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _registros.InicializarAsync();
            await RefrescarAsync();
        }
        catch (Exception)
        {
            ResumenLabel.Text = "No se pudo abrir la base de datos.";
        }
    }

    private async Task RefrescarAsync()
    {
        // Chip activo resaltado, los demás en estilo normal
        foreach (var (clave, chip) in _chips)
        {
            var activo = clave == _filtro;
            chip.Style = Tema.Estilo(activo ? "ChipFiltroActivo" : "ChipFiltro");
            if (chip.Content is Label etiqueta)
                etiqueta.Style = Tema.Estilo(activo ? "ChipTextoActivo" : "ChipTexto");
        }

        // Filtro por categoría + búsqueda por texto
        var todos = await _registros.ObtenerTodosAsync();
        IEnumerable<RegistroEco> datos = todos;

        if (Enum.TryParse<CategoriaEco>(_filtro, out var categoria))
            datos = datos.Where(r => r.Categoria == categoria);

        var texto = _texto.Trim();
        if (texto.Length > 0)
            datos = datos.Where(r => r.Descripcion.Contains(texto, StringComparison.OrdinalIgnoreCase));

        ListaCollection.ItemsSource = datos.Select(CrearFila).ToList();

        // Resumen y mensaje de lista vacía
        var hayDatos = todos.Count > 0;
        ResumenLabel.Text = hayDatos
            ? $"{todos.Count} {(todos.Count == 1 ? "registro" : "registros")} · {Formato.Co2(todos.Sum(r => r.CO2EvitadoKg))} kg de CO₂ evitados"
            : "Aún no has registrado actividades";

        VacioTitulo.Text = hayDatos ? "Sin resultados" : "Aún no tienes actividades";
        VacioDetalle.Text = hayDatos
            ? "Prueba con otra categoría o con otra palabra."
            : "Cuando registres una, aparecerá aquí.";
    }

    /// <summary>Convierte un registro en una fila y le da sus dos acciones: editar y eliminar.</summary>
    private RegistroVista CrearFila(RegistroEco registro) =>
        RegistroVista.Desde(registro) with
        {
            EditarCommand = new AsyncRelayCommand(() => EditarAsync(registro)),
            EliminarCommand = new AsyncRelayCommand(() => EliminarAsync(registro))
        };

    // Tocar la fila: abre el formulario en modo edición con el Id del registro
    private Task EditarAsync(RegistroEco registro) =>
        Shell.Current.GoToAsync(Rutas.FormularioEditar(registro.Categoria, registro.Id));

    // Botón de la fila: pide confirmación y elimina
    private async Task EliminarAsync(RegistroEco registro)
    {
        var confirmado = await _dialogos.ConfirmarAsync(
            "Eliminar actividad",
            $"¿Seguro que quieres eliminar «{registro.Descripcion}»? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmado)
            return;

        try
        {
            await _registros.EliminarAsync(registro);   // el evento RegistrosCambiaron refresca la lista
        }
        catch (Exception)
        {
            await _dialogos.MostrarAlertaAsync("No se pudo eliminar", "Inténtalo de nuevo en un momento.");
        }
    }

    private async void AlElegirFiltro(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is string clave && _chips.ContainsKey(clave))
        {
            _filtro = clave;
            await RefrescarAsync();
        }
    }

    private async void AlBuscar(object? sender, TextChangedEventArgs e)
    {
        _texto = e.NewTextValue ?? string.Empty;
        await RefrescarAsync();
    }

    private void AlAbrirMenu(object? sender, EventArgs e)
        => Shell.Current.FlyoutIsPresented = true;

    private async void AlRegistrar(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync(Rutas.Formulario);
}