using System.ComponentModel.DataAnnotations;

namespace MyBoletoApi.Application.Dtos;

public class CreateBoletoDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public string NomePagador { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string CpfCnpjPagador { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string NomeBeneficiario { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string CpfCnpjBeneficiario { get; set; } = string.Empty;

    [Required]
    public decimal Valor { get; set; }

    [Required]
    public DateTime DataVencimento { get; set; }

    public string? Observacao { get; set; }

    [Required]
    public Guid BancoId { get; set; }
}
