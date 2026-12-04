using FluentAssertions;
using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;
using GestaoProdutosApi.Services;
using Moq;

namespace GestaoProdutosApi.Tests.UnitTests;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _produtoRepoMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly ProdutoService _sut;

    public ProdutoServiceTests()
    {
        _produtoRepoMock = new Mock<IProdutoRepository>();
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _sut = new ProdutoService(_produtoRepoMock.Object, _categoriaRepoMock.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10.5)]
    public async Task CreateAsync_QuandoPrecoMenorOuIgualAZero_DeveLancarBusinessException(decimal precoInvalido)
    {
        var dto = new ProdutoCreateDto
        {
            Nome = "Mouse",
            Preco = precoInvalido,
            QuantidadeEstoque = 10,
            CategoriaId = 1
        };

        Func<Task> act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*preço*maior que zero*");
    }

    [Fact]
    public async Task CreateAsync_QuandoEstoqueNegativo_DeveLancarBusinessException()
    {
        var dto = new ProdutoCreateDto
        {
            Nome = "Mouse",
            Preco = 50m,
            QuantidadeEstoque = -1,
            CategoriaId = 1
        };

        Func<Task> act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*estoque*negativa*");
    }

    [Fact]
    public async Task CreateAsync_QuandoCategoriaNaoExiste_DeveLancarNotFoundException()
    {
        _categoriaRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        var dto = new ProdutoCreateDto
        {
            Nome = "Mouse",
            Preco = 50m,
            QuantidadeEstoque = 5,
            CategoriaId = 99
        };

        Func<Task> act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_QuandoValido_DeveRetornarProdutoResponseDto()
    {
        _categoriaRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _produtoRepoMock.Setup(r => r.AddAsync(It.IsAny<Produto>()))
            .ReturnsAsync((Produto p) =>
            {
                p.Id = 7;
                p.Categoria = new Categoria { Id = 1, Nome = "Periféricos" };
                return p;
            });

        var dto = new ProdutoCreateDto
        {
            Nome = "Mouse Gamer",
            Descricao = "16000 DPI",
            Preco = 199.90m,
            QuantidadeEstoque = 20,
            CategoriaId = 1
        };

        var result = await _sut.CreateAsync(dto);

        result.Id.Should().Be(7);
        result.Nome.Should().Be("Mouse Gamer");
        result.CategoriaNome.Should().Be("Periféricos");
    }

    [Fact]
    public async Task GetByIdAsync_QuandoNaoEncontrado_DeveLancarNotFoundException()
    {
        _produtoRepoMock.Setup(r => r.GetByIdAsync(123)).ReturnsAsync((Produto?)null);

        Func<Task> act = () => _sut.GetByIdAsync(123);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_QuandoNaoEncontrado_DeveLancarNotFoundException()
    {
        _produtoRepoMock.Setup(r => r.GetByIdAsync(123)).ReturnsAsync((Produto?)null);

        Func<Task> act = () => _sut.DeleteAsync(123);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
