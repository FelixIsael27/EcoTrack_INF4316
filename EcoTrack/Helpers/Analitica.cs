using EcoTrack.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcoTrack.Helpers
{
    public enum PeriodoEstadistica { Semana, Mes, Todo }

    public record ProgresoMeta(double Co2Semana, double Meta, double Porcentaje, bool Cumplida, int Racha, bool HoyRegistrado);
    public record BarraCategoria(CategoriaEco Categoria, string Nombre, double Kg, double Porcentaje, Color Color);
    public record PuntoGrafico(string Etiqueta, double Valor);
    public record Equivalencias(double KmEnAuto, double DiasDeArbol, double CargasDeCelular);
    public record Recomendacion(string Icono, string Titulo, string Detalle, int Prioridad);

    public record ResumenEstadistico(
        double TotalKg,
        int Registros,
        double PromedioPorDiaActivo,
        DateTime? MejorDia,
        double MejorDiaKg,
        double? VariacionPorcentual,
        IReadOnlyList<BarraCategoria> Categorias,
        IReadOnlyList<PuntoGrafico> Serie);

    /// <summary>
    /// Cálculos de las funcionalidades innovadoras: rachas, meta semanal, estadísticas,
    /// equivalencias ambientales, contexto de logros y recomendaciones personalizadas.
    /// Son funciones puras: reciben los registros y devuelven resultados, sin tocar pantalla ni base de datos.
    /// </summary>
    public static class Analitica
    {
        private static readonly string[] InicialesDia = { "D", "L", "M", "M", "J", "V", "S" };
        private static readonly string[] MesesCortos = { "ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic" };

        public static DateTime InicioSemana(DateTime dia) => dia.Date.AddDays(-(((int)dia.DayOfWeek + 6) % 7));

        // ───────────── Rachas ─────────────

        /// <summary>Días seguidos con actividad. Sigue viva si el último registro fue ayer.</summary>
        public static int RachaActual(IEnumerable<RegistroEco> registros, DateTime hoy)
        {
            var dias = registros.Select(r => r.Fecha.Date).ToHashSet();
            var dia = hoy.Date;

            if (!dias.Contains(dia))
                dia = dia.AddDays(-1);

            var racha = 0;
            while (dias.Contains(dia))
            {
                racha++;
                dia = dia.AddDays(-1);
            }

            return racha;
        }

        /// <summary>La racha más larga de toda la historia del usuario.</summary>
        public static int MejorRacha(IEnumerable<RegistroEco> registros)
        {
            var dias = registros.Select(r => r.Fecha.Date).Distinct().OrderBy(d => d).ToList();
            int mejor = 0, actual = 0;
            DateTime? anterior = null;

            foreach (var dia in dias)
            {
                actual = anterior is not null && (dia - anterior.Value).Days == 1 ? actual + 1 : 1;
                mejor = Math.Max(mejor, actual);
                anterior = dia;
            }

            return mejor;
        }

        // ───────────── Meta semanal ─────────────

        public static ProgresoMeta CalcularMeta(IReadOnlyList<RegistroEco> registros, double meta, DateTime hoy)
        {
            var lunes = InicioSemana(hoy);
            var co2 = registros
                .Where(r => r.Fecha.Date >= lunes && r.Fecha.Date <= lunes.AddDays(6))
                .Sum(r => r.CO2EvitadoKg);

            var porcentaje = meta > 0 ? co2 / meta : 0;
            var hoyRegistrado = registros.Any(r => r.Fecha.Date == hoy.Date);

            return new ProgresoMeta(co2, meta, porcentaje, porcentaje >= 1, RachaActual(registros, hoy), hoyRegistrado);
        }

        public static int SemanasConMetaCumplida(IReadOnlyList<RegistroEco> registros, double meta) =>
            meta <= 0
                ? 0
                : registros.GroupBy(r => InicioSemana(r.Fecha)).Count(g => g.Sum(r => r.CO2EvitadoKg) >= meta);

        // ───────────── Contexto para los logros ─────────────

        public static ContextoLogros CrearContexto(IReadOnlyList<RegistroEco> registros, double meta) => new(
            Registros: registros.Count,
            TotalCo2: registros.Sum(r => r.CO2EvitadoKg),
            MejorRacha: MejorRacha(registros),
            Categorias: registros.Select(r => r.Categoria).Distinct().Count(),
            KmTransporte: registros.Where(r => r.Categoria == CategoriaEco.Transporte).Sum(r => r.Cantidad),
            KgReciclados: registros.Where(r => r.Categoria == CategoriaEco.Residuos).Sum(r => r.Cantidad),
            LitrosAgua: registros.Where(r => r.Categoria == CategoriaEco.Agua).Sum(r => r.Cantidad),
            SemanasMeta: SemanasConMetaCumplida(registros, meta));

        // ───────────── Estadísticas ─────────────

        public static ResumenEstadistico Estadisticas(IReadOnlyList<RegistroEco> registros, PeriodoEstadistica periodo, DateTime hoy)
        {
            hoy = hoy.Date;

            DateTime? desde = periodo switch
            {
                PeriodoEstadistica.Semana => hoy.AddDays(-6),
                PeriodoEstadistica.Mes => hoy.AddDays(-29),
                _ => null
            };

            var actual = registros
                .Where(r => r.Fecha.Date <= hoy && (desde is null || r.Fecha.Date >= desde))
                .ToList();

            var total = actual.Sum(r => r.CO2EvitadoKg);

            // Variación frente al período anterior de la misma duración
            double? variacion = null;
            if (desde is { } inicio)
            {
                var dias = (hoy - inicio).Days + 1;
                var previo = SumaEntre(registros, inicio.AddDays(-dias), inicio.AddDays(-1));
                if (previo > 0)
                    variacion = (total - previo) / previo * 100;
            }

            // Día con más CO₂ evitado y promedio por día con actividad
            var porDia = actual
                .GroupBy(r => r.Fecha.Date)
                .Select(g => (Dia: g.Key, Kg: g.Sum(r => r.CO2EvitadoKg)))
                .ToList();

            DateTime? mejorDia = null;
            double mejorKg = 0;
            if (porDia.Count > 0)
            {
                var mejor = porDia.MaxBy(p => p.Kg);
                mejorDia = mejor.Dia;
                mejorKg = mejor.Kg;
            }

            // Reparto por categoría
            var categorias = Enum.GetValues<CategoriaEco>()
                .Select(c =>
                {
                    var kg = actual.Where(r => r.Categoria == c).Sum(r => r.CO2EvitadoKg);
                    return new BarraCategoria(c, CategoriaUi.Nombre(c), kg, total > 0 ? kg / total : 0, CategoriaUi.ColorDe(c));
                })
                .OrderByDescending(b => b.Kg)
                .ToList();

            return new ResumenEstadistico(
                total,
                actual.Count,
                porDia.Count > 0 ? total / porDia.Count : 0,
                mejorDia,
                mejorKg,
                variacion,
                categorias,
                Serie(registros, periodo, hoy));
        }

        private static double SumaEntre(IEnumerable<RegistroEco> registros, DateTime desde, DateTime hasta) =>
            registros.Where(r => r.Fecha.Date >= desde && r.Fecha.Date <= hasta).Sum(r => r.CO2EvitadoKg);

        /// <summary>Puntos del gráfico: 7 días, 6 tramos de 5 días, o los últimos 6 meses.</summary>
        private static List<PuntoGrafico> Serie(IReadOnlyList<RegistroEco> registros, PeriodoEstadistica periodo, DateTime hoy)
        {
            var puntos = new List<PuntoGrafico>();

            switch (periodo)
            {
                case PeriodoEstadistica.Semana:
                    for (var i = 6; i >= 0; i--)
                    {
                        var dia = hoy.AddDays(-i);
                        puntos.Add(new PuntoGrafico(InicialesDia[(int)dia.DayOfWeek], SumaEntre(registros, dia, dia)));
                    }
                    break;

                case PeriodoEstadistica.Mes:
                    for (var i = 5; i >= 0; i--)
                    {
                        var fin = hoy.AddDays(-5 * i);
                        puntos.Add(new PuntoGrafico($"{fin.Day}/{fin.Month}", SumaEntre(registros, fin.AddDays(-4), fin)));
                    }
                    break;

                default:
                    for (var i = 5; i >= 0; i--)
                    {
                        var mes = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-i);
                        puntos.Add(new PuntoGrafico(MesesCortos[mes.Month - 1], SumaEntre(registros, mes, mes.AddMonths(1).AddDays(-1))));
                    }
                    break;
            }

            return puntos;
        }

        // ───────────── Equivalencias ambientales (valores aproximados) ─────────────

        public static Equivalencias Equivaler(double kgCo2) => new(
            KmEnAuto: kgCo2 / FactoresEmision.Transporte["Bicicleta"],   // 0,19 kg de CO₂ por km en auto
            DiasDeArbol: kgCo2 / (21.0 / 365),                           // un árbol absorbe ≈ 21 kg al año
            CargasDeCelular: kgCo2 / 0.008);                             // una carga de celular ≈ 8 g

        // ───────────── Recomendaciones personalizadas ─────────────

        public static IReadOnlyList<Recomendacion> Recomendar(
            IReadOnlyList<RegistroEco> registros,
            double meta,
            IReadOnlyList<LogroEstado> logros,
            DateTime hoy)
        {
            hoy = hoy.Date;

            if (registros.Count == 0)
            {
                return new[]
                {
                new Recomendacion("🌱", "Empieza hoy",
                    "Registra tu primera actividad: incluso un viaje corto en bicicleta suma al CO₂ evitado.", 100)
            };
            }

            var lista = new List<Recomendacion>();
            var progreso = CalcularMeta(registros, meta, hoy);
            var diaSemana = (int)(hoy - InicioSemana(hoy)).TotalDays;   // 0 = lunes

            // 1) Racha en peligro
            if (progreso.Racha >= 2 && !progreso.HoyRegistrado)
            {
                lista.Add(new Recomendacion("🔥", $"Protege tu racha de {progreso.Racha} días",
                    "Todavía no registras nada hoy. Una actividad rápida mantiene tu racha.", 90));
            }

            // 2) Estado de la meta semanal
            if (progreso.Cumplida)
            {
                lista.Add(new Recomendacion("🎉", "Meta semanal cumplida",
                    "Puedes subir tu meta desde Mi perfil para seguir retándote.", 40));
            }
            else if (progreso.Porcentaje >= 0.8)
            {
                lista.Add(new Recomendacion("🎯", "¡Casi lo logras!",
                    $"Te faltan {Formato.Co2(progreso.Meta - progreso.Co2Semana)} kg de CO₂ para tu meta semanal.", 85));
            }
            else if (diaSemana >= 2 && progreso.Porcentaje < 0.5)
            {
                var ejemplo = 10 * FactoresEmision.Transporte["Bicicleta"];
                lista.Add(new Recomendacion("🎯", "Tu meta semanal va lenta",
                    $"Llevas {Formato.Co2(progreso.Co2Semana)} de {Formato.Numero(progreso.Meta)} kg. " +
                    $"Un viaje de 10 km en bicicleta aporta ≈ {Formato.Co2(ejemplo)} kg.", 80));
            }

            // 3) Un logro está cerca
            var cerca = logros
                .Where(l => !l.EstaDesbloqueado && l.Porcentaje >= 0.6)
                .OrderByDescending(l => l.Porcentaje)
                .FirstOrDefault();

            if (cerca is not null)
            {
                lista.Add(new Recomendacion("🏅", $"Cerca del logro «{cerca.Definicion.Titulo}»",
                    $"Llevas {cerca.TextoProgreso}. ¡Ya casi!", 70));
            }

            // 4) Una categoría que llevas tiempo sin usar
            var limite = hoy.AddDays(-14);
            var olvidadas = Enum.GetValues<CategoriaEco>()
                .Where(c => !registros.Any(r => r.Categoria == c && r.Fecha.Date >= limite))
                .Select(c => (Categoria: c, Ultimo: registros.Where(r => r.Categoria == c).Select(r => (DateTime?)r.Fecha.Date).Max()))
                .OrderBy(x => x.Ultimo ?? DateTime.MinValue)
                .ToList();

            if (olvidadas.Count > 0)
            {
                var categoria = olvidadas[0].Categoria;
                lista.Add(new Recomendacion("💡", $"Prueba con {CategoriaUi.Nombre(categoria)}", ConsejoDe(categoria), 60));
            }

            // 5) Reconocer tu categoría más fuerte
            var total = registros.Sum(r => r.CO2EvitadoKg);
            if (total > 0)
            {
                var fuerte = Enum.GetValues<CategoriaEco>()
                    .Select(c => (Categoria: c, Kg: registros.Where(r => r.Categoria == c).Sum(r => r.CO2EvitadoKg)))
                    .MaxBy(x => x.Kg);

                var parte = fuerte.Kg / total;
                if (parte >= 0.5)
                {
                    lista.Add(new Recomendacion("📊", $"Tu fuerte es {CategoriaUi.Nombre(fuerte.Categoria)}",
                        $"{parte:P0} de tu CO₂ evitado viene de ahí. ¡Sigue así!", 30));
                }
            }

            if (lista.Count == 0)
            {
                lista.Add(new Recomendacion("✅", "Vas muy bien",
                    "Sigue registrando tus actividades para mantener tu ritmo.", 10));
            }

            return lista.OrderByDescending(r => r.Prioridad).Take(3).ToList();
        }

        private static string ConsejoDe(CategoriaEco categoria) => categoria switch
        {
            CategoriaEco.Transporte => "Hace más de dos semanas que no registras transporte limpio. Para trayectos cortos, caminar o usar bicicleta evita emisiones.",
            CategoriaEco.Energia => "Hace tiempo que no registras ahorro de energía. Desconectar aparatos en stand-by suma sin esfuerzo.",
            CategoriaEco.Residuos => "Hace tiempo que no registras reciclaje. Separar plástico y cartón es un buen comienzo.",
            _ => "Hace tiempo que no registras ahorro de agua. Una ducha más corta ahorra agua y la energía para calentarla."
        };
    }
}
