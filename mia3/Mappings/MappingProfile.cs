using AutoMapper;
using mia3.DTOs;
using mia3.Models;

namespace mia3.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Мапінг між DTO та сутностями
        CreateMap<CreateVehicleDto, Vehicle>();
        CreateMap<CreateMechanicDto, Mechanic>();
        CreateMap<RepairOrder, RepairOrderResponseDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        // Мапінг між сутностями та BSON-документами MongoDB
        CreateMap<Vehicle, VehicleDocument>().ReverseMap();
        CreateMap<Mechanic, MechanicDocument>().ReverseMap();
        CreateMap<RepairOrder, RepairOrderDocument>().ReverseMap();
    }
}