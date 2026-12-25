using AutoMapper;
using Marketplace.Application.Models.Artist;
using Marketplace.Application.Models.Buyer;
using Marketplace.Application.Models.Category;
using Marketplace.Application.Models.Download;
using Marketplace.Application.Models.Product;
using Marketplace.Application.Models.Purchase;
using Marketplace.Domain.Entities;
using Marketplace.ValueObjects;

namespace Marketplace.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<Username, string>().ConvertUsing(x => x.Value);
        CreateMap<Email, string>().ConvertUsing(x => x.Value);
        CreateMap<CategoryName, string>().ConvertUsing(x => x.Value);
        CreateMap<CategoryDescription, string?>().ConvertUsing(x => x.Value);
        CreateMap<ProductTitle, string>().ConvertUsing(x => x.Value);
        CreateMap<ProductDescription, string?>().ConvertUsing(x => x.Value);
        CreateMap<FileUrl, string>().ConvertUsing(x => x.Value);
        CreateMap<Price, decimal>().ConvertUsing(x => x.Value);

        CreateMap<Artist, ArtistModel>();
        CreateMap<Buyer, BuyerModel>();
        CreateMap<Category, CategoryModel>();

        CreateMap<Product, ProductModel>()
            .ForMember(dest => dest.ArtistId, opt => opt.MapFrom(src => src.Artist != null ? src.Artist.Id : Guid.Empty))
            .ForMember(dest => dest.ArtistUsername, opt => opt.MapFrom(src => src.Artist != null ? src.Artist.Username.Value : string.Empty))
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category != null ? src.Category.Id : Guid.Empty))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name.Value : string.Empty))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price != null ? src.Price.Value : (decimal?)null))
            .ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => src.FileUrl != null ? src.FileUrl.Value : null));

        CreateMap<Purchase, PurchaseModel>()
            .ForMember(dest => dest.BuyerId, opt => opt.MapFrom(src => src.Buyer.Id))
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.Id))
            .ForMember(dest => dest.PurchasePrice, opt => opt.MapFrom(src => src.PurchasePrice.Value))
            .ForMember(dest => dest.DownloadsCount, opt => opt.MapFrom(src => src.Downloads.Count));

        CreateMap<Download, DownloadModel>()
            .ForMember(dest => dest.PurchaseId, opt => opt.MapFrom(src => src.Purchase.Id));
    }
}