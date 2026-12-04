using System.ComponentModel.DataAnnotations;

namespace GestaoProdutosApi.Models.Validations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class PrecoMaiorQueZeroAttribute : ValidationAttribute
{
    public PrecoMaiorQueZeroAttribute()
        : base("O preço do produto deve ser maior que zero.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return false;
        }

        return value is decimal preco && preco > 0m;
    }
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class EstoqueNaoNegativoAttribute : ValidationAttribute
{
    public EstoqueNaoNegativoAttribute()
        : base("A quantidade em estoque não pode ser negativa.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return false;
        }

        return value is int estoque && estoque >= 0;
    }
}
