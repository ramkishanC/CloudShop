using AutoMapper;
using Catalog.API.DTOs.Request;
using Catalog.API.DTOs.Response;
using Catalog.API.Entities;

namespace Catalog.API.Mapper
{
    public class CatalogProfile : Profile
    {
        public CatalogProfile()
        {
            CreateMap<Product, WishlistItem>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ProductPrice, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.ImageBase64))
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is generated separately
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<WishlistItem, WishlistResponseDto>();

            CreateMap<AddWishlistDto, WishlistItem>();

            CreateMap<CreateReviewDto, Review>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.HelpfulCount, opt => opt.Ignore())
                .ForMember(dest => dest.IsVerifiedPurchase, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => true));

            CreateMap<Review, ReviewResponseDto>()
                .ForMember(dest => dest.SellerReply, opt => opt.Ignore());
        }
    }
}
