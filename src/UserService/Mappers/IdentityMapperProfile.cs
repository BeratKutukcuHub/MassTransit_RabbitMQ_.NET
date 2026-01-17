using AutoMapper;
using SharedBlocks.Shared.Domain.DTOs;
using UserService.DTOs;
using UserService.Entities;

namespace UserService.Mappers
{
    public class IdentityMapperProfile : Profile
    {
        public IdentityMapperProfile()
        {
            CreateMap<Identity, IdentityUserCreateEvent>().ReverseMap();
        }
    }
}
