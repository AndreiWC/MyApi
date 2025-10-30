namespace MyBoletoApi.Domain.Entities;

public class Boleto
{
    public Guid Id { get; set; }
    public string NomePagador { get; set; } = string.Empty;
    public string CpfCnpjPagador { get; set; } = string.Empty;
    public string NomeBeneficiario { get; set; } = string.Empty;
    public string CpfCnpjBeneficiario { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string? Observacao { get; set; }

    // Foreign key
    public Guid BancoId { get; set; }
    public Banco? Banco { get; set; }
}
