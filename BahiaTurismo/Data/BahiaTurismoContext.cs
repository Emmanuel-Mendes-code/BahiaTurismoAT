using BahiaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace BahiaTurismo.Data
{
    public class BahiaTurismoContext : DbContext
    {
        public BahiaTurismoContext(DbContextOptions<BahiaTurismoContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<CidadeDestino> CidadesDestino { get; set; }
        public DbSet<PaisDestino> PaisesDestino { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PaisDestino>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Sigla).IsRequired().HasMaxLength(3);
            });

            modelBuilder.Entity<CidadeDestino>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
                entity.HasOne(c => c.Pais)
                    .WithMany(p => p.Cidades)
                    .HasForeignKey(c => c.PaisDestinoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PacoteTuristico>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Titulo).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Preco).HasPrecision(18, 2);
                entity.HasQueryFilter(p => p.DeletedAt == null);
                entity.HasMany(p => p.Destinos)
                    .WithMany(c => c.PacotesTuristicos)
                    .UsingEntity(j => j.ToTable("PacoteTuristicoDestinos"));
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(c => c.Email).IsUnique();
            });

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.NomeCliente).IsRequired().HasMaxLength(150);
                entity.HasOne(r => r.Cliente)
                    .WithMany(c => c.Reservas)
                    .HasForeignKey(r => r.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r => r.PacoteTuristico)
                    .WithMany(p => p.Reservas)
                    .HasForeignKey(r => r.PacoteTuristicoId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId, r.DataReserva })
                    .IsUnique();
            });
        }
    }
}