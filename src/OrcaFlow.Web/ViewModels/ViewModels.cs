using System.ComponentModel.DataAnnotations;

namespace OrcaFlow.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Senha é obrigatória")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    public bool RememberMe { get; set; }
}

public class CreateQuoteViewModel
{
    [Required(ErrorMessage = "Cliente é obrigatório")]
    public Guid ClientId { get; set; }

    [Required(ErrorMessage = "Data de validade é obrigatória")]
    [DataType(DataType.Date)]
    public DateTime ValidUntil { get; set; }

    public string? Notes { get; set; }
    public string? TermsAndConditions { get; set; }
}

public class AddItemViewModel
{
    public Guid QuoteId { get; set; }
    public Guid? ProductId { get; set; }

    [Required(ErrorMessage = "Nome do produto é obrigatório")]
    [StringLength(200)]
    public string? ProductName { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Preço inválido")]
    public decimal UnitPrice { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
    public decimal Quantity { get; set; } = 1;

    [Required]
    public string? Unit { get; set; } = "un";

    [Range(0, 100, ErrorMessage = "Desconto deve ser entre 0 e 100")]
    public decimal DiscountPercent { get; set; }

    public string? Description { get; set; }
}

public class ClientViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(200)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? CompanyName { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? Document { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }
}

public class ProductViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(200)]
    public string? Name { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Preço inválido")]
    public decimal UnitPrice { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? SKU { get; set; }

    [Required(ErrorMessage = "Unidade é obrigatória")]
    [StringLength(20)]
    public string? Unit { get; set; } = "un";

    [StringLength(100)]
    public string? Category { get; set; }
}
