
using Microsoft.EntityFrameworkCore;
using Tienda.Models;
using Tienda.Models.Interfaces;

namespace Tienda.Data
{
    public class TiendaContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public TiendaContext(DbContextOptions<TiendaContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Destinatario> Destinatarios { get; set; }

        public DbSet<Envio> Envios { get; set; }

        public DbSet<Paquete> Paquetes { get; set; }

        public DbSet<EstadosEnvio> EstadoEnvios { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        public DbSet<EstadosPago> EstadoPagos { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Sucursal> Sucursales { get; set; }

        public DbSet<Departamento> Departamentos { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is IAuditable && (e.State == EntityState.Added || e.State == EntityState.Modified));

            var usuarioActual = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Sistema";

            foreach (var entityEntry in entries)
            {
                var entity = (IAuditable)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    entity.FechaCreacion = DateTime.Now;
                    entity.CreadoPor = usuarioActual;
                }
                else
                {

                    Entry(entity).Property(x => x.FechaCreacion).IsModified = false;
                    Entry(entity).Property(x => x.CreadoPor).IsModified = false;

                    entity.FechaModificacion = DateTime.Now;
                    entity.ModificadoPor = usuarioActual;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>()
                .HasOne(e => e.Rol)
                .WithMany(d => d.Usuarios)
                .HasForeignKey(e => e.RolId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Usuario)
                .WithMany(c => c.Envios)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Destinatario)
                .WithMany(d => d.Envios)
                .HasForeignKey(e => e.DestinatarioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Envio>()
                .HasOne(e => e.EstadoEnvio)
                .WithMany(ee => ee.Envios)
                .HasForeignKey(e => e.EstadoEnvioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Sucursal)
                .WithMany(ee => ee.Envios)
                .HasForeignKey(e => e.SucursalId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Paquete>()
                .HasOne(p => p.Envio)
                .WithMany(e => e.Paquetes)
                .HasForeignKey(p => p.EnvioId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Paquete>()
                .HasOne(e => e.Categoria)
                .WithMany(ee => ee.Paquetes)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Envio)
                .WithMany(e => e.Pagos)
                .HasForeignKey(p => p.pagoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Pago>()
                .HasOne(e => e.EstadoPago)
                .WithMany(ee => ee.Pagos)
                .HasForeignKey(e => e.EstadosPagosId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Sucursal>()
                .HasOne(e => e.Departamento)
                .WithMany(ee => ee.Sucursales)
                .HasForeignKey(e => e.DepartamentoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
