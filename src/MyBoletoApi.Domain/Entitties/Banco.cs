namespace MyBoletoApi.Domain.Entities;

public class Banco
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoBanco { get; set; } = string.Empty;
    public decimal PercentualJuros { get; set; } // ex: 2.5 => 2.5%
}
