using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    public class NavegacionService : INavegacionService
    {
        public Task VolverAsync() => Shell.Current.GoToAsync("..");

        public Task IrAAsync(string ruta) => Shell.Current.GoToAsync(ruta);

        public Task EntrarAlInicioAsync()
        {
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
            (Shell.Current as AppShell)?.ActualizarCabecera();
            return Shell.Current.GoToAsync(Rutas.Inicio);
        }

        public void ActualizarCabecera() => (Shell.Current as AppShell)?.ActualizarCabecera();
    }
}
