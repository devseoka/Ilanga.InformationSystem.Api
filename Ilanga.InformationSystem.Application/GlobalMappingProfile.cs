using AutoMapper;
using Ilanga.InformationSystem.Application.ServiceModels;
using Ilanga.InformationSystem.Domain.Models;

namespace Ilanga.InformationSystem.Application
{
    public class GlobalMappingProfile : Profile
    {
        public GlobalMappingProfile()
        {
            CreateMap<DataModelBase, ServiceModelBase>()
                .ForMember(dst => dst.IsDeleted, opts => opts.MapFrom(src => src.IsDeleted))
                .ForMember(dst => dst.DateCreated, opts => opts.MapFrom(src => src.CreatedAt))
                .ForMember(dst => dst.LastUpdated, opts => opts.MapFrom(src => src.UpdatedAt))
                .ForMember(dst => dst.LastUpdatedBy, opts => opts.MapFrom(src => src.LUserUpdate))
                .ReverseMap();

            CreateMap<User, UserSM>()
                .ForMember(dst => dst.IsDeleted, opts => opts.MapFrom(src => !src.IsDeleted))
                .ForMember(dst => dst.DateCreated, opts => opts.MapFrom(src => src.CreatedAt))
                .ForMember(dst => dst.LastUpdated, opts => opts.MapFrom(src => src.UpdatedAt))
                .ForMember(dst => dst.LastUpdatedBy, opts => opts.MapFrom(src => src.LUserUpdate))
                .ForMember(dst => dst.EmailAddress, opts => opts.MapFrom(src => src.Email))
                .AfterMap((src, dst) =>
                {
                    if (!string.IsNullOrWhiteSpace(src.Name))
                    {
                        var parts = src.Name.Split(',', 2, StringSplitOptions.TrimEntries);
                        dst.Surname = parts.Length > 0 ? parts[0] : string.Empty;
                        dst.FirstName = parts.Length > 1 ? parts[1] : string.Empty;
                    }
                    else
                    {
                        dst.Surname = string.Empty;
                        dst.FirstName = string.Empty;
                    }
                });
            CreateMap<UserSM, User>()
                .ForMember(dst => dst.IsDeleted, opts => opts.MapFrom(src => !src.IsDeleted))
                .ForMember(dst => dst.CreatedAt, opts => opts.MapFrom(src => src.DateCreated))
                .ForMember(dst => dst.UpdatedAt, opts => opts.MapFrom(src => src.LastUpdated))
                .ForMember(dst => dst.LUserUpdate, opts => opts.MapFrom(src => src.LastUpdatedBy))
                .ForMember(dst => dst.Email, opts => opts.MapFrom(src => src.EmailAddress))
                .AfterMap((src, dst) =>
                {
                    dst.Name = $"{src.Surname}, {src.FirstName}";
                });

        }
    }
}