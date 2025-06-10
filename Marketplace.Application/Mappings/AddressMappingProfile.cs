using AutoMapper;
using Marketplace.Application.Commands.Address;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

public class AddressMappingProfile : Profile
{
    public AddressMappingProfile()
    {

        CreateMap<StoreAddressCommand, Address>()
            .ForMember(dest => dest.AddressVO, opt => opt.MapFrom(src =>
                new AddressVO(src.Region, src.City, src.Street, src.PostalCode)));

        CreateMap<Address, AddressResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "Unknown"))
            .ForMember(dest => dest.Region, opt => opt.MapFrom(src => src.AddressVO.Region))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.AddressVO.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.AddressVO.Street))
            .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.AddressVO.PostalCode))
            .ForMember(dest => dest.FullAddress, opt => opt.MapFrom(src => src.AddressVO.ToString()));

        //CreateMap<AddressResponse, Address>()
        //    .ForMember(dest => dest.AddressVO, opt => opt.MapFrom(src =>
        //        new AddressVO(src.Region, src.City, src.Street, src.PostalCode)))
        //    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()));

        //CreateMap<UpdateAddressCommand, Address>()
        //    .ForMember(dest => dest.AddressVO,  opt => opt.MapFrom(src =>
        //        new AddressVO(src.Region, src.City, src.Street, src.PostalCode)))
        //    .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
