using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Contexto;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Promocion> Promociones { get; set; }
    public DbSet<Sesion> Sesiones { get; set; }
    public DbSet<ItemsPedido> ItemsPedidos { get; set; }
    public DbSet<TipoEntrega> TiposEntrega { get; set; }

    public DbSet<RegistroAuditoria> RegistrosAuditoria { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurarUsuario(modelBuilder);
        ConfigurarProducto(modelBuilder);
        ConfigurarPromocion(modelBuilder);
        ConfigurarSesion(modelBuilder);
        ConfigurarTipoEntrega(modelBuilder);
        ConfigurarPedido(modelBuilder);
        ConfigurarAuditoria(modelBuilder);
    }

    private static void ConfigurarUsuario(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Apellido)
                .IsRequired()
                .HasMaxLength(25);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.Telefono)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(u => u.Contrasena)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(u => u.Rol)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
        });
    }

    private static void ConfigurarProducto(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Codigo)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(p => p.Codigo).IsUnique();

            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(p => p.Precio)
                .IsRequired();

            entity.Property(p => p.LineaProducto)
                .HasMaxLength(100);

            entity.Property(p => p.Categoria)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            entity.Property(p => p.EstadoActivo)
                .IsRequired();

            entity.Property(p => p.LinksImagenes)
                .HasConversion(
                    v => string.Join("|", v ?? Enumerable.Empty<string>()),
                    v => (v ?? string.Empty)
                        .Split('|', StringSplitOptions.RemoveEmptyEntries)
                        .ToList())
                .HasMaxLength(2000);
        });
    }

    private static void ConfigurarPromocion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Promocion>(entity =>
        {
            entity.ToTable("Promociones");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.FechaDesde).IsRequired();
            entity.Property(p => p.FechaHasta).IsRequired();
            entity.Property(p => p.PorcentajeDescuento).IsRequired();

            entity.HasMany(p => p.Productos)
                .WithMany()
                .UsingEntity(j => j.ToTable("PromocionProducto"));
        });
    }

    private static void ConfigurarSesion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sesion>(entity =>
        {
            entity.ToTable("Sesiones");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Token)
                .IsRequired()
                .HasMaxLength(200);
            entity.HasIndex(s => s.Token).IsUnique();

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(s => s.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurarTipoEntrega(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoEntrega>(entity =>
        {
            entity.ToTable("TiposEntrega");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(t => t.Nombre).IsUnique();

            entity.Property(t => t.Precio)
                .IsRequired();
        });
    }

    private static void ConfigurarPedido(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Direccion)
                .HasMaxLength(200);

            entity.Property(p => p.FechaPedido);
            entity.Property(p => p.FechaUltimoCambioEstado);

            entity.Property(p => p.PrecioTotal).IsRequired();

            entity.Property(p => p.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            entity.HasOne(p => p.TipoEntrega)
                .WithMany()
                .HasForeignKey(p => p.TipoEntregaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(p => p.ListaItems)
                .WithOne()
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Ignore(p => p.ListaPromocionesAplicadas);
        });

        modelBuilder.Entity<ItemsPedido>(entity =>
        {
            entity.ToTable("ItemsPedidos");
            entity.HasKey(ip => ip.Id);

            entity.Property(ip => ip.Cantidad).IsRequired();

            entity.HasOne(ip => ip.Producto)
                .WithMany()
                .HasForeignKey(ip => ip.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarAuditoria(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RegistroAuditoria>(entity =>
        {
            entity.ToTable("RegistrosAuditoria");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.FechaHora).IsRequired();

            entity.Property(r => r.NombreEntidad)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.DescripcionCambio)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(r => r.UsuarioResponsable)
                .IsRequired()
                .HasMaxLength(200);
        });
    }
}
