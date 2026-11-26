using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Services
{
    /// <summary>Permite que un ViewModel muestre alertas y confirmaciones sin conocer la pantalla.</summary>
    public interface IDialogService
    {
        Task MostrarAlertaAsync(string titulo, string mensaje, string aceptar = "OK");

        /// <summary>Pregunta Sí/No al usuario. Devuelve true si aceptó.</summary>
        Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Aceptar", string cancelar = "Cancelar");
    }
}
