using AutoMapper;
using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.WinForms.ViewModels;

namespace RestaurantManagementApp.WinForms.Mapping
{
    public class CatalogMappingProfile : Profile
    {
        public CatalogMappingProfile()
        {
            // Item mappings
            CreateMap<ItemDto, ItemViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.ItemCode))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ItemName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.CategoryIds, opt => opt.MapFrom(src => src.CategoryIds))
                .ForMember(dest => dest.CategoryNames, opt => opt.MapFrom(src => src.CategoryNames))
                .ForMember(dest => dest.CurrentPrice, opt => opt.MapFrom(src => src.CurrentPrice))
                .ForMember(dest => dest.CurrentPriceEffectiveFrom, opt => opt.MapFrom(src => src.CurrentPriceEffectiveFrom))
                .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Currency));

            // Reverse mappings: ViewModel -> DTO for create/update flows
            CreateMap<ItemViewModel, CreateItemDto>()
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.CategoryIds, opt => opt.MapFrom(src => src.CategoryIds));

            CreateMap<ItemViewModel, UpdateItemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.CategoryIds, opt => opt.MapFrom(src => src.CategoryIds));

            // ItemPrice mappings
            CreateMap<ItemPriceDto, ItemPriceViewModel>();

            CreateMap<ItemPriceViewModel, CreateItemPriceDto>();

            CreateMap<ItemPriceViewModel, UpdateItemPriceDto>();

            // Category mappings
            CreateMap<ItemCategoryDto, CategoryViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemCategoryCode, opt => opt.MapFrom(src => src.ItemCategoryCode))
                .ForMember(dest => dest.ItemCategoryName, opt => opt.MapFrom(src => src.ItemCategoryName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId))
                .ForMember(dest => dest.ParentCategoryName, opt => opt.MapFrom(src => src.ParentCategoryName));

            CreateMap<CategoryViewModel, CreateItemCategoryDto>()
                .ForMember(dest => dest.ItemCategoryCode, opt => opt.MapFrom(src => src.ItemCategoryCode))
                .ForMember(dest => dest.ItemCategoryName, opt => opt.MapFrom(src => src.ItemCategoryName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId));

            CreateMap<CategoryViewModel, UpdateItemCategoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemCategoryCode, opt => opt.MapFrom(src => src.ItemCategoryCode))
                .ForMember(dest => dest.ItemCategoryName, opt => opt.MapFrom(src => src.ItemCategoryName))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId));
        }
    }
}
