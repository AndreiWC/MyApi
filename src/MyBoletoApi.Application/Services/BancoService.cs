using AutoMapper;
using MyBoletoApi.Application.Dtos;
using MyBoletoApi.Application.Interfaces;
using MyBoletoApi.Domain.Repositories.Interfaces;
using MyBoletoApi.Domain.Entities;

namespace MyBoletoApi.Application.Services;

public class BancoService : IBancoService
{
    private readonly IBancoRepository _repo;
    private readonly IMapper _mapper;

    public BancoService(IBancoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task AddBancoAsync(CreateBancoDto dto)
    {
        var banco = _mapper.Map<Banco>(dto);
        await _repo.AddAsync(banco);
    }

    public async Task<List<BancoDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<BancoDto>>(list);
    }

    public async Task<BancoDto?> GetByCodigoAsync(string codigo)
    {
        var banco = await _repo.GetByCodigoAsync(codigo);
        return banco is null ? null : _mapper.Map<BancoDto>(banco);
    }
}
