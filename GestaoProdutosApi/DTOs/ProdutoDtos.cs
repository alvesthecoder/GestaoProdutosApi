using System.ComponentModel.DataAnnotations;
using GestaoProdutosApi.Models.Validations;

namespace GestaoProdutosApi.DTOs;

public class ProdutoCreateDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [PrecoMaiorQueZero]
    public decimal Preco { get; set; }

    [EstoqueNaoNegativo]
    public int QuantidadeEstoque { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoriaId deve ser maior que zero.")]
    public int CategoriaId { get; set; }
}

public class ProdutoUpdateDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [PrecoMaiorQueZero]
    public decimal Preco { get; set; }

    [EstoqueNaoNegativo]
    public int QuantidadeEstoque { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoriaId deve ser maior que zero.")]
    public int CategoriaId { get; set; }
}

public class ProdutoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public DateTime DataCadastro { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
}
