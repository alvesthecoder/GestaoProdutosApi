using FluentAssertions;
using GestaoProdutosApi.Data;
using GestaoProdutosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoProdutosApi.Tests.UnitTests;

public class ModelConfigurationTests
{
    [Fact]
    public void CategoriaAtivo_DeveUsarSentinelTrue_ParaNaoPerderValorFalseNoSqlServer()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=.;Database=ModelOnly;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        using var context = new AppDbContext(options);
        var property = context.Model.FindEntityType(typeof(Categoria))!.FindProperty(nameof(Categoria.Ativo))!;

        property.GetDefaultValue().Should().Be(true);
        property.Sentinel.Should().Be(true);
    }
}
