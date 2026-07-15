using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class SaleItemUploadDTO : BaseDTO, IValidatableObject
{
    // Identificação
    [Required(ErrorMessage = "Sequencial do item é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Sequencial do item deve ser maior que zero.")]
    public int ItemSequential { get; set; }

    public int? ProductId { get; set; }
    
    [StringLength(14, ErrorMessage = "EAN deve ter no máximo 14 caracteres.")]
    public string Ean { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrição do produto é obrigatória.")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Descrição deve ter entre 1 e 500 caracteres.")]
    public string ProductDescription { get; set; } = string.Empty;

    // Quantidade e Valores
    [StringLength(3, ErrorMessage = "Unidade deve ter no máximo 3 caracteres.")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quantidade é obrigatória.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "Preço unitário é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Preço unitário deve ser maior ou igual a zero.")]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Desconto deve ser maior ou igual a zero.")]
    public decimal Discount { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Acréscimo deve ser maior ou igual a zero.")]
    public decimal Addition { get; set; }

    [Required(ErrorMessage = "Total do item é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Total do item deve ser maior ou igual a zero.")]
    public decimal TotalItem { get; set; }

    // Situação
    public bool IsCancelled { get; set; }

    // Dados tributários
    [StringLength(maximumLength: 8, MinimumLength = 8, ErrorMessage = "NCM deve ter extamente 8 caracteres.")]
    public string Ncm { get; set; } = string.Empty;
    
    [StringLength(maximumLength: 7, MinimumLength = 7, ErrorMessage = "CEST deve ter extamente 7 caracteres.")]
    public string Cest { get; set; } = string.Empty;
    
    [StringLength(maximumLength: 4, MinimumLength = 4, ErrorMessage = "CFOP deve ter extamente 4 caracteres.")]
    public string Cfop { get; set; } = string.Empty;
    
    [StringLength(maximumLength: 3, MinimumLength = 3, ErrorMessage = "CST deve ter extamente 3 caracteres.")]
    public string Cst { get; set; } = string.Empty;
    
    [StringLength(maximumLength: 3, MinimumLength = 3, ErrorMessage = "CSOSN deve ter extamente 3 caracteres.")]
    public string Csosn { get; set; } = string.Empty;
    
    [StringLength(maximumLength: 6, MinimumLength = 6, ErrorMessage = "Classificação tributária deve ter extamente 6 caracteres.")]
    public string TaxClassification { get; set; } = string.Empty;
    
    [Range(0, 100, ErrorMessage = "Alíquota ICMS deve estar entre 0 e 100.")]
    public decimal IcmsAliquot { get; set; }
    
    [Range(0, 100, ErrorMessage = "Alíquota PIS deve estar entre 0 e 100.")]
    public decimal PisAliquot { get; set; }
    
    [Range(0, 100, ErrorMessage = "Alíquota COFINS deve estar entre 0 e 100.")]
    public decimal CofinsAliquot { get; set; }

    public bool IsValidTotal()
    {
        var calculatedTotal = (Quantity * UnitPrice) - Discount + Addition;
        return Math.Abs(calculatedTotal - TotalItem) < 0.01m;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!(ProductId.HasValue || !string.IsNullOrEmpty(Ean)))
        {
            yield return new ValidationResult(
                "É necessário informar ProductId ou EAN.",
                [nameof(ProductId), nameof(Ean)]);
        }

        if (!IsValidTotal())
        {
            yield return new ValidationResult(
                "Total do item inválido. Deve ser igual a (Quantidade × Preço) - Desconto + Acréscimo.",
                [nameof(TotalItem)]);
        }
    }
}

public static class SaleItemUploadMapper
{
    extension(Model.SaleUpload.SaleItemUpload model)
    {
        public SaleItemUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new SaleItemUploadDTO();

            return new SaleItemUploadDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,

                ItemSequential = model.ItemSequential,
                ProductId = model.ProductId,
                Ean = model.Ean,
                ProductDescription = model.ProductDescription,

                Unit = model.Unit,
                Quantity = model.Quantity,
                UnitPrice = model.UnitPrice,
                Discount = model.Discount,
                Addition = model.Addition,
                TotalItem = model.TotalItem,

                IsCancelled = model.IsCancelled,

                Ncm = model.Ncm,
                Cest = model.Cest,
                Cfop = model.Cfop,
                Cst = model.Cst,
                Csosn = model.Csosn,
                TaxClassification = model.TaxClassification,

                IcmsAliquot = model.IcmsAliquot,
                PisAliquot = model.PisAliquot,
                CofinsAliquot = model.CofinsAliquot
            };
        }

        public SaleItemUploadDTO ModelToDTO()
        {
            if (model is null)
                return new SaleItemUploadDTO();

            return model.ShallowModelToDTO();
        }
    }

    extension(SaleItemUploadDTO dto)
    {
        public Model.SaleUpload.SaleItemUpload DTOToModel()
        {
            return new Model.SaleUpload.SaleItemUpload
            {
                Id = dto.Id,
                ShortId = dto.ShortId,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,

                ItemSequential = dto.ItemSequential,
                ProductId = dto.ProductId,
                Ean = dto.Ean,
                ProductDescription = dto.ProductDescription,

                Unit = dto.Unit,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                Discount = dto.Discount,
                Addition = dto.Addition,
                TotalItem = dto.TotalItem,

                IsCancelled = dto.IsCancelled,

                Ncm = dto.Ncm,
                Cest = dto.Cest,
                Cfop = dto.Cfop,
                Cst = dto.Cst,
                Csosn = dto.Csosn,
                TaxClassification = dto.TaxClassification,

                IcmsAliquot = dto.IcmsAliquot,
                PisAliquot = dto.PisAliquot,
                CofinsAliquot = dto.CofinsAliquot
            };
        }

        public Either<ValidationResult, Model.SaleUpload.SaleItemUpload> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);

            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();

                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return dto.DTOToModel();
        }
    }
}
