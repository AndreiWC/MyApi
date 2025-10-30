using AutoMapper;
using MyBoletoApi.Application.Dtos;
using MyBoletoApi.Domain.Entities;

namespace MyBoletoApi.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateBancoDto, Banco>();
        CreateMap<Banco, BancoDto>();

        CreateMap<CreateBoletoDto, Boleto>();
        CreateMap<Boleto, BoletoDto>();
    }
}
