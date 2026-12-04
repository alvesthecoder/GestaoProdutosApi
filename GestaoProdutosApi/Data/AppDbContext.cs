using System.Text;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Services;
using Microsoft.EntityFrameworkCore;

namespace GestaoProdutosApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.SenhaHash).IsRequired().HasMaxLength(256);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            entity.Property(u => u.DataCriacao).IsRequired();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Descricao).HasMaxLength(300);
            // Sentinel = true: sem ele o EF omite 'false' no INSERT e o DEFAULT(1) do SQL Server sobrescreve o valor.
            entity.Property(c => c.Ativo).IsRequired().HasDefaultValue(true).HasSentinel(true);
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produtos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Descricao).HasMaxLength(500);
            entity.Property(p => p.Preco).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(p => p.QuantidadeEstoque).IsRequired();
            entity.Property(p => p.DataCadastro).IsRequired();

            entity.HasOne(p => p.Categoria)
                  .WithMany(c => c.Produtos)
                  .HasForeignKey(p => p.CategoriaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        byte[] adminSalt = Encoding.UTF8.GetBytes("SeedAdminSalt001");
        byte[] userSalt = Encoding.UTF8.GetBytes("SeedUserSalt0002");

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                Nome = "Administrador",
                Email = "admin@gestaoprodutos.com",
                SenhaHash = PasswordHasher.HashWithSalt("Admin@123", adminSalt),
                Role = "Admin",
                DataCriacao = seedDate
            },
            new Usuario
            {
                Id = 2,
                Nome = "Usuário Padrão",
                Email = "user@gestaoprodutos.com",
                SenhaHash = PasswordHasher.HashWithSalt("User@123", userSalt),
                Role = "User",
                DataCriacao = seedDate
            }
        );

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria
            {
                Id = 1,
                Nome = "Eletrônicos",
                Descricao = "Dispositivos eletrônicos, notebooks e smartphones.",
                Ativo = true
            },
            new Categoria
            {
                Id = 2,
                Nome = "Periféricos",
                Descricao = "Teclados, mouses, monitores e headsets.",
                Ativo = true
            },
            new Categoria
            {
                Id = 3,
                Nome = "Escritório",
                Descricao = "Cadeiras ergonômicas, mesas e suprimentos.",
                Ativo = true
            }
        );

        modelBuilder.Entity<Produto>().HasData(
            new Produto
            {
                Id = 1,
                Nome = "Notebook Pro 15",
                Descricao = "Notebook corporativo 16GB RAM SSD 512GB.",
                Preco = 5499.90m,
                QuantidadeEstoque = 12,
                DataCadastro = seedDate,
                CategoriaId = 1
            },
            new Produto
            {
                Id = 2,
                Nome = "Teclado Mecânico RGB",
                Descricao = "Teclado mecânico ABNT2 switch brown.",
                Preco = 349.50m,
                QuantidadeEstoque = 30,
                DataCadastro = seedDate,
                CategoriaId = 2
            }
        );
    }
}
