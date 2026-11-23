using AutoMapper;
using ServiceHub.Domain.Entities;

namespace ServiceHub.Application.Mappings;

/// <summary>
/// AutoMapper profile for Domain to DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mappings will be added here as DTOs are created
        // Example:
        // CreateMap<Service, ServiceDto>().ReverseMap();
        // CreateMap<CreateServiceCommand, Service>();
    }
}