using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PracticaFinal.DatosSql;
using PracticaFinal.DatosSql.Interfaces;
using PracticaFinal.DatosSql.Repositorios;
using PracticaFinal.Servicios.Interfaces;
using PracticaFinal.Servicios.Mapping;
using PracticaFinal.Servicios.Servicios;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaFinal.Infraestructura
{
    public static class DI
    {
        private static IServiceProvider? _serviceProvider;
        public static void ConfigurarDI()
        {
            var services = new ServiceCollection();

            services.AddDbContext<PracticaFinalDbContext>(options =>
            {
                options.UseSqlServer(ConfigurationManager
                    .ConnectionStrings["MiConexion"].ConnectionString);
            });

            services.AddScoped<IPaisRepositorio, PaisRepositorio>();//Aca si no esta implementada la interfaz va a salir error

            services.AddScoped<IPaisServicio, PaisServicio>();

            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            _serviceProvider = services.BuildServiceProvider();
            //return services.BuildServiceProvider();
        }
        public static IServiceProvider? ServiceProvider =>
            _serviceProvider ?? throw new NotImplementedException("DEPENDENCIAS NO ESTABLECIDAS");

    }
}
