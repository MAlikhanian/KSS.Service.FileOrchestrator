using AutoMapper;
using KSS.Entity;
using KSS.Dto;

namespace KSS.Api.MappingProfile
{
    public class BaseMappingProfile : Profile
    {
        public BaseMappingProfile()
        {
            CreateMap<StorageInstance, StorageInstanceDto>().ReverseMap();
            CreateMap<StorageInstanceAddDto, StorageInstance>();
            CreateMap<StorageInstanceUpdateDto, StorageInstance>();
        }
    }
}
