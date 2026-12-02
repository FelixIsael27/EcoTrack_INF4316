using EcoTrack.Services;

namespace EcoTrack.Views;

public partial class LoginPage : ContentPage
{
    private readonly IAuthService _auth;
    private readonly INavegacionService _navegacion;
    private readonly IDialogService _dialogos;
    private bool _ocupado;

    public LoginPage(IAuthService auth, INavegacionService navegacion, IDialogService dialogos)
    {
        InitializeComponent();
        _auth = auth;
        _navegacion = navegacion;
        _dialogos = dialogos;
    }

    // Cada vez que aparece el login (al abrir la app o tras cerrar sesión) arranca limpio.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        CorreoEntry.Text = string.Empty;
        ClaveEntry.Text = string.Empty;
        ClaveEntry.IsPassword = true;
        MostrarButton.Text = "Mostrar";
        ErrorLabel.IsVisible = false;

        // Si el usuario pidió mantener la sesión, se entra directo a la app
        try
        {
            if (await _auth.RestaurarSesionAsync())
                await _navegacion.EntrarAlInicioAsync();
        }
        catch (Exception)
        {
            // Sin sesión guardada (o sin poder leerla): se queda en el login
        }
    }

    private async void AlEntrar(object? sender, EventArgs e)
    {
        if (_ocupado)
            return;

        var correo = CorreoEntry.Text?.Trim() ?? string.Empty;
        var clave = ClaveEntry.Text ?? string.Empty;

        // 1) Campos obligatorios
        if (correo.Length == 0 || clave.Length == 0)
        {
            MostrarError("Escribe tu correo y tu contraseña.");
            return;
        }

        // 2) Formato mínimo del correo
        if (!correo.Contains('@'))
        {
            MostrarError("Escribe un correo válido.");
            return;
        }

        _ocupado = true;
        try
        {
            // 3) Las credenciales se comparan con los usuarios guardados en SQLite
            var correcto = await _auth.IniciarSesionAsync(correo, clave, RecordarCheck.IsChecked);
            if (!correcto)
            {
                MostrarError("Correo o contraseña incorrectos.");
                ClaveEntry.Text = string.Empty;
                return;
            }

            ErrorLabel.IsVisible = false;
            await _navegacion.EntrarAlInicioAsync();
        }
        catch (Exception)
        {
            MostrarError("No se pudo iniciar sesión. Inténtalo de nuevo.");
        }
        finally
        {
            _ocupado = false;
        }
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }

    private void AlMostrarClave(object? sender, EventArgs e)
    {
        ClaveEntry.IsPassword = !ClaveEntry.IsPassword;
        MostrarButton.Text = ClaveEntry.IsPassword ? "Mostrar" : "Ocultar";
    }

    private async void AlOlvideClave(object? sender, EventArgs e)
        => await _dialogos.MostrarAlertaAsync("Recuperar contraseña",
            "EcoTrack guarda las cuentas solo en este dispositivo, así que no puede enviarte un correo. " +
            "Si olvidaste tu contraseña, crea una cuenta nueva.");

    private async void AlCrearPerfil(object? sender, EventArgs e)
        => await _navegacion.IrAAsync(Rutas.Registro);
}