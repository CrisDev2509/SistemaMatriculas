using Application.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User Mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Dni, opt => opt.MapFrom(src => src.Dni))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone != null ? src.Phone : null))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

        CreateMap<User, UserDetailDto>()
            .IncludeBase<User, UserDto>()
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
            .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.Account));

        CreateMap<Account, AccountDto>();

        // Enrollment Mappings
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.EnrollmentType, opt => opt.MapFrom(src => src.EnrollmentType.ToString()))
            .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => src.Grade.ToString()))
            .ForMember(dest => dest.Section, opt => opt.MapFrom(src => src.Section.ToString()))
            .ForMember(dest => dest.EnrollmentState, opt => opt.MapFrom(src => src.EnrollmentState.ToString()));

        CreateMap<Enrollment, EnrollmentDetailDto>()
            .IncludeBase<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.Payment, opt => opt.MapFrom(src => src.Payment))
            .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.Documents));

        // Payment Mappings
        CreateMap<Payment, PaymentDto>()
            .ForMember(dest => dest.PaymentState, opt => opt.MapFrom(src => src.PaymentState.ToString()))
            .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod.ToString()));

        // Document Mappings
        CreateMap<Document, DocumentDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.Url, opt => opt.Ignore()); // Se asigna manualmente
    }
}