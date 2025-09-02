using Microsoft.EntityFrameworkCore;
using AplicacionPOWII.Models;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Data
{
    public class ApplicationDbContext : DbContext
    {
        [RequiresUnreferencedCode("This constructor may require unreferenced code.")]
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ DbSets (Tablas en la BD)
        public DbSet<Granja> Granjas { get; set; }
        public DbSet<Galpon> Galpones { get; set; }
        public DbSet<Pollo> Pollos { get; set; }
        public DbSet<ProductoFinal> ProductosFinales { get; set; }
        public DbSet<Raza> Razas { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<InventarioAlimento> InventarioAlimentos { get; set; }
        //public DbSet<Usuario> Usuarios { get; set; }
        // public DbSet<RolUsuario> RolesUsuario { get; set; }

        // ✅ Configuraciones adicionales (si las necesitas)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ejemplo: nombres de tablas personalizados
            modelBuilder.Entity<Granja>().ToTable("Granjas");
            modelBuilder.Entity<Galpon>().ToTable("Galpones");
            modelBuilder.Entity<Pollo>().ToTable("Pollos");
            modelBuilder.Entity<ProductoFinal>().ToTable("ProductosFinales");
            modelBuilder.Entity<Raza>().ToTable("Razas");
            modelBuilder.Entity<Empleado>().ToTable("Empleados");
            modelBuilder.Entity<Proveedor>().ToTable("Proveedores");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Pedido>().ToTable("Pedidos");
            modelBuilder.Entity<DetallePedido>().ToTable("DetallesPedido");
            modelBuilder.Entity<InventarioAlimento>().ToTable("InventarioAlimentos");
            //modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            // modelBuilder.Entity<RolUsuario>().ToTable("RolesUsuario");
        }
    }
}
