using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using practicaexamencsharp.src.Modules.Jugadores.Domain.Entities;

namespace practicaexamencsharp.src.Shared.Configuration
{
    public class JugadorConfiguration : IEntityTypeConfiguration<Jugador>
    {
        public void Configure(EntityTypeBuilder<Jugador> builder)
        {
            builder.ToTable("Jugadores");

            builder.HasKey(j => j.Id);

            builder.Property(j => j.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(j => j.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(j => j.Edad)
                .IsRequired();

            builder.Property(j => j.Dorsal)
                .IsRequired();

            builder.Property(j => j.Posicion)
                .HasMaxLength(50);
                
            builder.Property(j => j.Pais)
                .HasMaxLength(50);
        }
    }
}