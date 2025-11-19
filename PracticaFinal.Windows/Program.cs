using Microsoft.Extensions.DependencyInjection;
using PracticaFinal.Infraestructura;
using PracticaFinal.Servicios.Interfaces;

namespace PracticaFinal.Windows
{
    internal static class Program
    {
        public static IServiceProvider _serviceProvider = null!;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //_serviceProvider = DI.ConfigurarDI();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            DI.ConfigurarDI();
            //IPaisServicio paisServicio=AppServices.ServiceProvider
            //    .GetRequiredService<IPaisServicio>();
            Application.Run(new FrmPrincipal());
        }
    }
}