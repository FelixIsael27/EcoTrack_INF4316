using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.ViewsModels
{
    /// <summary>Pantalla «Crear cuenta»: valida cada campo, muestra los errores inline y crea el usuario.</summary>
    public partial class RegistroUsuarioViewModel : ObservableObject
    {
        private static readonly Regex FormatoCorreo = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private readonly IAuthService _auth;
        private readonly IDialogService _dialogos;
        private readonly INavegacionService _navegacion;

        // Los errores solo se muestran después del primer intento de crear la cuenta
        private bool _intentoCrear;

        public RegistroUsuarioViewModel(IAuthService auth, IDialogService dialogos, INavegacionService navegacion)
        {
            _auth = auth;
            _dialogos = dialogos;
            _navegacion = navegacion;
        }

        // ───────────── Campos ─────────────

        [ObservableProperty] private string _nombre = string.Empty;
        [ObservableProperty] private string _correo = string.Empty;
        [ObservableProperty] private string _clave = string.Empty;
        [ObservableProperty] private string _confirmarClave = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TextoMostrar))]
        private bool _ocultarClaves = true;

        public string TextoMostrar => OcultarClaves ? "Mostrar contraseñas" : "Ocultar contraseñas";

        // ───────────── Errores inline ─────────────

        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorNombre))] private string _errorNombre = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorCorreo))] private string _errorCorreo = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorClave))] private string _errorClave = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorConfirmar))] private string _errorConfirmar = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorGeneral))] private string _errorGeneral = string.Empty;

        public bool TieneErrorNombre => ErrorNombre.Length > 0;
        public bool TieneErrorCorreo => ErrorCorreo.Length > 0;
        public bool TieneErrorClave => ErrorClave.Length > 0;
        public bool TieneErrorConfirmar => ErrorConfirmar.Length > 0;
        public bool TieneErrorGeneral => ErrorGeneral.Length > 0;

        // ───────────── Reglas de validación, una por campo ─────────────

        private static string? ValidarNombre(string? texto)
        {
            var nombre = texto?.Trim() ?? string.Empty;

            if (nombre.Length == 0)
                return "Escribe tu nombre.";
            if (nombre.Length < 2)
                return "El nombre debe tener al menos 2 letras.";
            if (nombre.Length > 40)
                return "El nombre no puede superar los 40 caracteres.";
            if (!nombre.All(c => char.IsLetter(c) || c == ' ' || c == '\'' || c == '-' || c == '.'))
                return "El nombre solo puede tener letras y espacios.";

            return null;
        }

        private static string? ValidarCorreo(string? texto)
        {
            var correo = texto?.Trim() ?? string.Empty;

            if (correo.Length == 0)
                return "Escribe tu correo.";
            if (correo.Length > 80)
                return "El correo no puede superar los 80 caracteres.";
            if (!FormatoCorreo.IsMatch(correo))
                return "Escribe un correo válido, por ejemplo nombre@correo.com.";

            return null;
        }

        private static string? ValidarClave(string? clave)
        {
            if (string.IsNullOrEmpty(clave))
                return "Crea una contraseña.";
            if (clave.Length < 8)
                return "La contraseña debe tener al menos 8 caracteres.";
            if (clave.Any(char.IsWhiteSpace))
                return "La contraseña no puede tener espacios.";
            if (!clave.Any(char.IsLetter) || !clave.Any(char.IsDigit))
                return "La contraseña debe incluir al menos una letra y un número.";

            return null;
        }

        private string? ValidarConfirmar(string? confirmar)
        {
            if (string.IsNullOrEmpty(confirmar))
                return "Repite la contraseña para confirmarla.";
            if (confirmar != Clave)
                return "Las contraseñas no coinciden.";

            return null;
        }

        // ───────────── Validación en vivo (después del primer intento) ─────────────

        partial void OnNombreChanged(string value)
        {
            if (_intentoCrear) ErrorNombre = ValidarNombre(value) ?? string.Empty;
        }

        partial void OnCorreoChanged(string value)
        {
            if (_intentoCrear) ErrorCorreo = ValidarCorreo(value) ?? string.Empty;
        }

        partial void OnClaveChanged(string value)
        {
            if (!_intentoCrear) return;

            ErrorClave = ValidarClave(value) ?? string.Empty;
            ErrorConfirmar = ValidarConfirmar(ConfirmarClave) ?? string.Empty;
        }

        partial void OnConfirmarClaveChanged(string value)
        {
            if (_intentoCrear) ErrorConfirmar = ValidarConfirmar(value) ?? string.Empty;
        }

        private bool ValidarTodo()
        {
            ErrorGeneral = string.Empty;
            ErrorNombre = ValidarNombre(Nombre) ?? string.Empty;
            ErrorCorreo = ValidarCorreo(Correo) ?? string.Empty;
            ErrorClave = ValidarClave(Clave) ?? string.Empty;
            ErrorConfirmar = ValidarConfirmar(ConfirmarClave) ?? string.Empty;

            return !(TieneErrorNombre || TieneErrorCorreo || TieneErrorClave || TieneErrorConfirmar);
        }

        // ───────────── Comandos ─────────────

        [RelayCommand]
        private void AlternarClaves() => OcultarClaves = !OcultarClaves;

        [RelayCommand]
        private async Task CrearCuentaAsync()
        {
            _intentoCrear = true;

            if (!ValidarTodo())
                return;

            try
            {
                var usuario = await _auth.RegistrarAsync(Nombre, Correo, Clave);

                await _dialogos.MostrarAlertaAsync("¡Cuenta creada!",
                    $"Bienvenido a EcoTrack, {usuario.Nombre}. Ya puedes registrar tu primera actividad.");
                await _navegacion.EntrarAlInicioAsync();
            }
            catch (ValorDuplicadoException ex)
            {
                // El correo es un campo único: el aviso va inline, debajo del correo
                ErrorCorreo = ex.Message;
            }
            catch (Exception)
            {
                ErrorGeneral = "No se pudo crear la cuenta. Inténtalo de nuevo.";
            }
        }

        [RelayCommand]
        private Task VolverAsync() => _navegacion.VolverAsync();
    }
}
