using EcoTrack.Services;
using EcoTrack.Views;
using EcoTrack.ViewsModels;
using Microsoft.Extensions.Logging;

namespace EcoTrack
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>();

            // Servicios: una sola instancia para toda la app, así los datos se comparten entre pantallas.
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IRegistroService, RegistroService>();
            builder.Services.AddSingleton<ILogroService, LogroService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<INavegacionService, NavegacionService>();

            // ViewModels del formulario: uno por entidad y uno para la pantalla.
            builder.Services.AddTransient<TransporteViewModel>();
            builder.Services.AddTransient<EnergiaViewModel>();
            builder.Services.AddTransient<ReciclajeViewModel>();
            builder.Services.AddTransient<AguaViewModel>();
            builder.Services.AddTransient<ActivityFormViewModel>();
            builder.Services.AddTransient<RegistroUsuarioViewModel>();
            builder.Services.AddTransient<PerfilViewModel>();
            builder.Services.AddTransient<EstadisticasViewModel>();
            builder.Services.AddTransient<LogrosViewModel>();

            // Shell y páginas: el contenedor les inyecta los servicios por constructor.
            builder.Services.AddTransient<AppShell>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<ActivitiesPage>();
            builder.Services.AddTransient<ActivityFormPage>();
            builder.Services.AddTransient<RegistroUsuarioPage>();
            builder.Services.AddTransient<PerfilPage>();
            builder.Services.AddTransient<EstadisticasPage>();
            builder.Services.AddTransient<LogrosPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
