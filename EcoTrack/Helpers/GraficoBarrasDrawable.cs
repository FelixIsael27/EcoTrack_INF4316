using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Helpers
{
    /// <summary>Dibuja el gráfico de barras de la pantalla de Estadísticas con Microsoft.Maui.Graphics.</summary>
    public class GraficoBarrasDrawable : IDrawable
    {
        private static readonly Color ColorBarra = Color.FromArgb("#1E7A4D");
        private static readonly Color ColorVacia = Color.FromArgb("#4D8F9C94");
        private static readonly Color ColorTexto = Color.FromArgb("#8FA396");

        public IReadOnlyList<PuntoGrafico> Puntos { get; set; } = Array.Empty<PuntoGrafico>();

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (Puntos.Count == 0)
                return;

            const float margenSuperior = 6f;
            const float altoEtiqueta = 22f;

            var maximo = Puntos.Max(p => p.Valor);
            if (maximo <= 0)
                maximo = 1;

            var altoUtil = dirtyRect.Height - altoEtiqueta - margenSuperior;
            var baseY = margenSuperior + altoUtil;
            var anchoColumna = dirtyRect.Width / Puntos.Count;
            var anchoBarra = Math.Min(40f, anchoColumna * 0.6f);

            canvas.FontSize = 11;
            canvas.FontColor = ColorTexto;

            for (var i = 0; i < Puntos.Count; i++)
            {
                var punto = Puntos[i];
                var alto = (float)(punto.Valor / maximo) * altoUtil;
                alto = punto.Valor > 0 ? Math.Max(alto, 4f) : 3f;

                var x = i * anchoColumna + (anchoColumna - anchoBarra) / 2;

                canvas.FillColor = punto.Valor > 0 ? ColorBarra : ColorVacia;
                canvas.FillRoundedRectangle(x, baseY - alto, anchoBarra, alto, 4);

                canvas.DrawString(punto.Etiqueta, i * anchoColumna, baseY + 4, anchoColumna, altoEtiqueta,
                    HorizontalAlignment.Center, VerticalAlignment.Top);
            }
        }
    }
}
