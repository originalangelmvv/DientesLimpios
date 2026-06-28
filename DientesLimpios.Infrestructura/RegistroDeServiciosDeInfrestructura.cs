using DientesLimpios.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Infrestructura.Notificaciones;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infrestructura
{
    public static  class RegistroDeServiciosDeInfrestructura
    {
        public static IServiceCollection AgregarServiciosDeInfraestructura(this IServiceCollection services)
        {
            services.AddScoped<IServicioNotificaciones, ServicioCorreos>();
            return services;
        }
    }
}
