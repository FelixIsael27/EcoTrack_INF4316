using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EcoTrack.Helpers
{
    public static class Numeros
    {
        /// <summary>Lee un número escrito como "2,5" o "2.5".</summary>
        public static bool TryLeer(string? texto, out double valor)
        {
            valor = 0;
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            var normal = texto.Trim().Replace(',', '.');
            return double.TryParse(normal, NumberStyles.Float, CultureInfo.InvariantCulture, out valor)
                   && !double.IsNaN(valor)
                   && !double.IsInfinity(valor);
        }
    }
}
