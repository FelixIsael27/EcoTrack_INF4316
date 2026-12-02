using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcoTrack.Helpers;
using EcoTrack.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.ViewsModels
{
    /// <summary>Pantalla «Mi perfil»: datos de la cuenta, meta semanal y cambio de contraseña.</summary>
    public partial class PerfilViewModel : ObservableObject
    {
        private readonly IAuthService _auth;
        private readonly IRegistroService _registros;
        private readonly ILogroService _logros;
        private readonly IDialogService _dialogos;
        private readonly INavegacionService _navegacion;

        private bool _intentoPerfil;

        public PerfilViewModel(
            IAuthService auth,
            IRegistroService registros,
            ILogroService logros,
            IDialogService dialogos,
            INavegacionService navegacion)
        {
            _auth = auth;
            _registros = registros;
            _logros = logros;
            _dialogos = dialogos;
            _navegacion = navegacion;
        }

        // ───────────── Datos del perfil ─────────────

        [ObservableProperty] private string _nombre = string.Empty;
        [ObservableProperty] private string _metaTexto = string.Empty;
        [ObservableProperty] private string _correo = string.Empty;
        [ObservableProperty] private string _miembroDesde = string.Empty;
        [ObservableProperty] private string _resumenTexto = string.Empty;

        // ───────────── Cambio de contraseña ─────────────

        [ObservableProperty] private string _claveActual = string.Empty;
        [ObservableProperty] private string _claveNueva = string.Empty;
        [ObservableProperty] private string _confirmarClave = string.Empty;

        // ───────────── Errores inline ─────────────

        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorNombre))] private string _errorNombre = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorMeta))] private string _errorMeta = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorClaveActual))] private string _errorClaveActual = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorClaveNueva))] private string _errorClaveNueva = string.Empty;
        [ObservableProperty][NotifyPropertyChangedFor(nameof(TieneErrorConfirmar))] private string _errorConfirmar = string.Empty;

        public bool TieneErrorNombre => ErrorNombre.Length > 0;
        public bool TieneErrorMeta => ErrorMeta.Length > 0;
        public bool TieneErrorClaveActual => ErrorClaveActual.Length > 0;
        public bool TieneErrorClaveNueva => ErrorClaveNueva.Length > 0;
        public bool TieneErrorConfirmar => ErrorConfirmar.Length > 0;

        // ───────────── Reglas de validación ─────────────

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

        private static string? ValidarMeta(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "Escribe tu meta semanal en kg de CO₂.";
            if (!Numeros.TryLeer(texto, out var meta))
                return "La meta debe ser un número, por ejemplo 5 o 7,5.";
            if (meta < 0.5)
                return "La meta debe ser de al menos 0,5 kg por semana.";
            if (meta > 100)
                return "La meta no puede superar los 100 kg por semana.";

            return null;
        }

        private static string? ValidarClaveNueva(string? clave)
        {
            if (string.IsNullOrEmpty(clave))
                return "Escribe la contraseña nueva.";
            if (clave.Length < 8)
                return "La contraseña debe tener al menos 8 caracteres.";
            if (clave.Any(char.IsWhiteSpace))
                return "La contraseña no puede tener espacios.";
            if (!clave.Any(char.IsLetter) || !clave.Any(char.IsDigit))
                return "La contraseña debe incluir al menos una letra y un número.";

            return null;
        }

        partial void OnNombreChanged(string value)
        {
            if (_intentoPerfil) ErrorNombre = ValidarNombre(value) ?? string.Empty;
        }

        partial void OnMetaTextoChanged(string value)
        {
            if (_intentoPerfil) ErrorMeta = ValidarMeta(value) ?? string.Empty;
        }

        // ───────────── Cargar ─────────────

        [RelayCommand]
        private async Task CargarAsync()
        {
            if (_auth.UsuarioActual is not { } usuario)
                return;

            _intentoPerfil = false;

            Nombre = usuario.Nombre;
            Correo = usuario.Correo;
            MetaTexto = Formato.Numero(usuario.MetaSemanalKg);
            MiembroDesde = $"Miembro desde el {usuario.CreadoEn:dd/MM/yyyy}";

            ErrorNombre = string.Empty;
            ErrorMeta = string.Empty;
            LimpiarClaves();

            var registros = await _registros.ObtenerTodosAsync();
            var logros = await _logros.ObtenerEstadoAsync();
            var desbloqueados = logros.Count(l => l.EstaDesbloqueado);

            ResumenTexto = $"{registros.Count} {(registros.Count == 1 ? "registro" : "registros")} · " +
                           $"{desbloqueados} de {logros.Count} logros";
        }

        private void LimpiarClaves()
        {
            ClaveActual = string.Empty;
            ClaveNueva = string.Empty;
            ConfirmarClave = string.Empty;
            ErrorClaveActual = string.Empty;
            ErrorClaveNueva = string.Empty;
            ErrorConfirmar = string.Empty;
        }

        // ───────────── Guardar perfil ─────────────

        [RelayCommand]
        private async Task GuardarPerfilAsync()
        {
            _intentoPerfil = true;

            ErrorNombre = ValidarNombre(Nombre) ?? string.Empty;
            ErrorMeta = ValidarMeta(MetaTexto) ?? string.Empty;

            if (TieneErrorNombre || TieneErrorMeta)
                return;

            Numeros.TryLeer(MetaTexto, out var meta);

            try
            {
                await _auth.ActualizarPerfilAsync(Nombre, meta);
                _navegacion.ActualizarCabecera();

                await _dialogos.MostrarAlertaAsync("Perfil actualizado",
                    $"Tu meta semanal ahora es de {Formato.Numero(meta)} kg de CO₂.");
            }
            catch (Exception)
            {
                ErrorNombre = "No se pudo guardar el perfil. Inténtalo de nuevo.";
            }
        }

        // ───────────── Cambiar contraseña ─────────────

        [RelayCommand]
        private async Task CambiarClaveAsync()
        {
            ErrorClaveActual = string.IsNullOrEmpty(ClaveActual) ? "Escribe tu contraseña actual." : string.Empty;

            ErrorClaveNueva = ValidarClaveNueva(ClaveNueva) ?? string.Empty;
            if (!TieneErrorClaveNueva && ClaveNueva == ClaveActual)
                ErrorClaveNueva = "La contraseña nueva debe ser distinta a la actual.";

            ErrorConfirmar = string.IsNullOrEmpty(ConfirmarClave)
                ? "Repite la contraseña nueva."
                : ConfirmarClave != ClaveNueva ? "Las contraseñas no coinciden." : string.Empty;

            if (TieneErrorClaveActual || TieneErrorClaveNueva || TieneErrorConfirmar)
                return;

            try
            {
                var cambiada = await _auth.CambiarClaveAsync(ClaveActual, ClaveNueva);
                if (!cambiada)
                {
                    ErrorClaveActual = "La contraseña actual no es correcta.";
                    return;
                }

                LimpiarClaves();
                await _dialogos.MostrarAlertaAsync("Contraseña actualizada", "Usa la contraseña nueva la próxima vez que inicies sesión.");
            }
            catch (Exception)
            {
                ErrorClaveActual = "No se pudo cambiar la contraseña. Inténtalo de nuevo.";
            }
        }
    }
}
