using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;

namespace OpenSale.ERP.Interfaces;

public record PageQuery<TModel>(
    [StringLength(100, ErrorMessage = "A busca não pode exceder 100 caracteres.")]
    string? Search,
    string? SortBy,
    bool Desc = false,
    [Range(1, int.MaxValue, ErrorMessage = "A página deve ser maior ou igual a 1.")]
    int Page = 1,
    [Range(1, 100, ErrorMessage = "O tamanho da página deve estar entre 1 e 100.")]
    int PageSize = 20
) : IValidatableObject where TModel : BaseModel
{
    private Filter<TModel> Sort => string.IsNullOrWhiteSpace(SortBy) ? new Filter<TModel>(e => e.UpdatedAt) : SortBy;
    public QueryFilter<TModel> ToFilter() => new(Search, (Page - 1) * PageSize, PageSize, Sort, Desc);
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ToFilter().SortBy is string)
            yield return new ValidationResult($"A coluna '{SortBy}' não existe para ordenação.", [nameof(SortBy)]);
    }
}
