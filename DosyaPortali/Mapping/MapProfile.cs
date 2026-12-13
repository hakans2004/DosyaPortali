using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;

namespace DosyaPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>().ReverseMap();

            CreateMap<AppUser, UserModel>();

            CreateMap<AppRole, RoleModel>();

            CreateMap<FileItem, FileModel>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
                .ForMember(d => d.UploadedBy, o => o.MapFrom(s => s.AppUser.FullName));
        }
    }
}