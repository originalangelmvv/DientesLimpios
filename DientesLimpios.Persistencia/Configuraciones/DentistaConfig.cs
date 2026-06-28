using DientesLimpios.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Persistencia.Configuraciones
{
    public class DentistaConfig : IEntityTypeConfiguration<Dentista>
    {
        public void Configure(EntityTypeBuilder<Dentista> builder)
        {
            //builder.ToTable("Dentistas");

            builder.Property(prop => prop.Nombre)
                .HasMaxLength(250)
                .IsRequired();

            builder.ComplexProperty(prop => prop.Email, accion =>
            {
                accion.Property(equals => equals.Valor).HasColumnName("Email").HasMaxLength(254);
            });
        }
    }
}
