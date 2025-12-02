using Microsoft.EntityFrameworkCore;
using ConsultorioDental.Models;

namespace ConsultorioDental.Data
{
    public class ConsultorioDentalContext : DbContext
    {
        public ConsultorioDentalContext(DbContextOptions<ConsultorioDentalContext> options)
            : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Dentista> Dentistas { get; set; }
        public DbSet<Motivo> Motivos { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Motivo>()
                .Property(m => m.CostoEstimado)
                .HasPrecision(18, 2); 

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Dentista)
                .WithMany(d => d.Citas)
                .HasForeignKey(c => c.DentistaID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Motivo)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MotivoID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
