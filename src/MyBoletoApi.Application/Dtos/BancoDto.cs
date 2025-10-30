namespace MyBoletoApi.Application.Dtos;

public class BancoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoBanco { get; set; } = string.Empty;
    public decimal PercentualJuros { get; set; }
}
