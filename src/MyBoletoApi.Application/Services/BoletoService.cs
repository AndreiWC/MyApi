using AutoMapper;
using MyBoletoApi.Application.Dtos;
using MyBoletoApi.Application.Interfaces;
using MyBoletoApi.Domain.Entities;
using MyBoletoApi.Domain.Repositories.Interfaces;

namespace MyBoletoApi.Application.Services;

public class BoletoService : IBoletoService
{
    private readonly IBoletoRepository _repo;
    private readonly IBancoRepository _bancoRepo;
    private readonly IMapper _mapper;

    public BoletoService(IBoletoRepository repo, IBancoRepository bancoRepo, IMapper mapper)
    {
        _repo = repo;
        _bancoRepo = bancoRepo;
        _mapper = mapper;
    }

    public async Task AddBoletoAsync(CreateBoletoDto dto)
    {
        var boleto = _mapper.Map<Boleto>(dto);
        await _repo.AddAsync(boleto);
    }

    public async Task<BoletoDto?> GetByIdAsync(Guid id)
    {
        var boleto = await _repo.GetByIdAsync(id);
        if (boleto == null) return null;

        // If overdue, apply bank interest (total %)
        if (DateTime.UtcNow.Date > boleto.DataVencimento.Date)
        {
            var banco = await _bancoRepo.GetByIdAsync(boleto.BancoId);
            var percentual = banco?.PercentualJuros ?? 0m;
            boleto.Valor = Math.Round(boleto.Valor * (1m + percentual / 100m), 2);
        }

        return _mapper.Map<BoletoDto>(boleto);
    }
}
