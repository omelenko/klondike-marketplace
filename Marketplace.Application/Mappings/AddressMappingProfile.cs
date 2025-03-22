using AutoMapper;
using Marketplace.Application.Commands.Address;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

public class AddressMappingProfile : Profile
{
    public AddressMappingProfile()
    {
        CreateMap<StoreAddressCommand, Address>()
            .ForMember(dest => dest.AddressVO, opt => opt.MapFrom(src =>
                new AddressVO(src.Region, src.City, src.Street, src.PostalCode)))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));

        //CreateMap<UpdateAddressCommand, Address>()
        //    .ForMember(dest => dest.AddressVO,  opt => opt.MapFrom(src =>
        //        new AddressVO(src.Region, src.City, src.Street, src.PostalCode)))
        //    .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
