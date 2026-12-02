using EcoTrack.Models;
using EcoTrack.Services;
using EcoTrack.Views;

namespace EcoTrack
{
    public partial class AppShell : Shell
    {
        private readonly IAuthService _auth;

        public AppShell(IAuthService auth)
        {
            InitializeComponent();
            _auth = auth;

            // El formulario se abre sobre la pantalla actual, no vive en el menú.
            Routing.RegisterRoute(Rutas.Formulario, typeof(ActivityFormPage));
            Routing.RegisterRoute(Rutas.Registro, typeof(RegistroUsuarioPage));
        }

        /// <summary>Muestra en la cabecera del menú lateral el nombre y el correo de quien tiene la sesión iniciada.</summary>
        public void ActualizarCabecera()
        {
            var usuario = _auth.UsuarioActual;

            NombreFlyoutLabel.Text = usuario?.Nombre ?? "Tu huella, bajo control";
            CorreoFlyoutLabel.Text = usuario?.Correo ?? string.Empty;
            CorreoFlyoutLabel.IsVisible = usuario is not null;
        }

        private async void AlRegistrar(object? sender, EventArgs e)
        {
            FlyoutIsPresented = false;

            // Evita abrir dos formularios apilados si ya estás en uno.
            if (CurrentState.Location.OriginalString.Contains(Rutas.Formulario))
            {
                return;
            }

            await GoToAsync(Rutas.Formulario);
        }

        private async void AlCerrarSesion(object? sender, EventArgs e)
        {
            FlyoutIsPresented = false;

            var confirmar = await DisplayAlertAsync("Cerrar sesión", "¿Quieres salir de tu perfil?", "Cerrar sesión", "Cancelar");
            if (!confirmar)
            {
                return;
            }

            _auth.CerrarSesion();
            FlyoutBehavior = FlyoutBehavior.Disabled;   // el menú vuelve a desaparecer
            await GoToAsync(Rutas.Login);
        }
    }
}

/// <summary>Rutas de navegación usadas por el Shell.</summary>
public static class Rutas
{
    public const string Login = "//login";
    public const string Inicio = "//inicio";
    public const string Actividades = "//actividades";
    public const string Estadisticas = "//estadisticas";
    public const string Logros = "//logros";
    public const string Perfil = "//perfil";

    public const string Formulario = "formulario";
    public const string Registro = "registro";

    /// <summary>Ruta del formulario en modo edición. Lleva la categoría y el Id, porque cada entidad tiene su propia tabla.</summary>
    public static string FormularioEditar(CategoriaEco categoria, int id) =>
        $"{Formulario}?categoria={categoria}&id={id}";
}