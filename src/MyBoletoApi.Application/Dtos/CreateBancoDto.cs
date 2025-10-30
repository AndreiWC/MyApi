using System.ComponentModel.DataAnnotations;

namespace MyBoletoApi.Application.Dtos;

public class CreateBancoDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string CodigoBanco { get; set; } = string.Empty;

    [Required]
    public decimal PercentualJuros { get; set; }
}
