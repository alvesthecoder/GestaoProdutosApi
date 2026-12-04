using FluentAssertions;
using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;
using GestaoProdutosApi.Services;
using Moq;

namespace GestaoProdutosApi.Tests.UnitTests;

public class CategoriaServiceTests
{
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock;
    private readonly CategoriaService _sut;

    public CategoriaServiceTests()
    {
        _categoriaRepoMock = new Mock<ICategoriaRepository>();
        _sut = new CategoriaService(_categoriaRepoMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoNaoEncontrada_DeveLancarNotFoundException()
    {
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Categoria?)null);

        Func<Task> act = () => _sut.GetByIdAsync(999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_QuandoPossuiProdutosVinculados_DeveLancarBusinessException()
    {
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Categoria { Id = 1, Nome = "Eletrônicos" });
        _categoriaRepoMock.Setup(r => r.HasProdutosAsync(1)).ReturnsAsync(true);

        Func<Task> act = () => _sut.DeleteAsync(1);

        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*produtos vinculados*");
    }

    [Fact]
    public async Task CreateAsync_QuandoValida_DeveRetornarCategoriaResponseDto()
    {
        _categoriaRepoMock.Setup(r => r.AddAsync(It.IsAny<Categoria>()))
            .ReturnsAsync((Categoria c) =>
            {
                c.Id = 5;
                return c;
            });

        var result = await _sut.CreateAsync(new CategoriaCreateDto
        {
            Nome = "Áudio",
            Descricao = "Fones e caixas",
            Ativo = true
        });

        result.Id.Should().Be(5);
        result.Nome.Should().Be("Áudio");
        result.Ativo.Should().BeTrue();
    }
}
