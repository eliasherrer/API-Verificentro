using AutoMapper;
using Test2.DTOs;
using Test2.Models;

namespace Test2.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {
            CreateMap<PagoInsertDto, Pago>();
            CreateMap<PagoUpdateDto, Pago>();
            CreateMap<Pago, PagoDto>();

            CreateMap<AutoInsertDto, Auto>();
            CreateMap<AutoUpdateDto, Auto>();
            CreateMap<Auto, AutoDto>();
        }
    }
}
