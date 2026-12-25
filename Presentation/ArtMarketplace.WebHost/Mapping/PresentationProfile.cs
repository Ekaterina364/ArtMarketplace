using ArtMarketplace.WebHost.Requests.Artist;
using ArtMarketplace.WebHost.Requests.Buyer;
using ArtMarketplace.WebHost.Requests.Category;
using ArtMarketplace.WebHost.Requests.Download;
using ArtMarketplace.WebHost.Requests.Product;
using ArtMarketplace.WebHost.Requests.Purchase;
using ArtMarketplace.WebHost.Responses.Artist;
using ArtMarketplace.WebHost.Responses.Buyer;
using ArtMarketplace.WebHost.Responses.Category;
using ArtMarketplace.WebHost.Responses.Download;
using ArtMarketplace.WebHost.Responses.Product;
using ArtMarketplace.WebHost.Responses.Purchase;
using AutoMapper;
using Marketplace.Application.Models.Artist;
using Marketplace.Application.Models.Buyer;
using Marketplace.Application.Models.Category;
using Marketplace.Application.Models.Download;
using Marketplace.Application.Models.Product;
using Marketplace.Application.Models.Purchase;

namespace ArtMarketplace.WebHost.Mapping;

public sealed class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        // artist
        CreateMap<ArtistModel, ArtistShortResponse>();
        CreateMap<ArtistModel, ArtistDetailedResponse>();
        CreateMap<CreateArtistRequest, CreateArtistModel>();
        CreateMap<CreateArtistModel, ArtistShortResponse>();
        CreateMap<CreateArtistModel, ArtistDetailedResponse>();

        // buyer
        CreateMap<BuyerModel, BuyerShortResponse>();
        CreateMap<BuyerModel, BuyerDetailedResponse>();
        CreateMap<CreateBuyerRequest, CreateBuyerModel>();
        CreateMap<CreateBuyerModel, BuyerShortResponse>();
        CreateMap<CreateBuyerModel, BuyerDetailedResponse>();

        // Category
        CreateMap<CategoryModel, CategoryShortResponse>();
        CreateMap<CategoryModel, CategoryDetailedResponse>();
        CreateMap<CreateCategoryRequest, CreateCategoryModel>();
        CreateMap<CreateCategoryModel, CategoryShortResponse>();
        CreateMap<CreateCategoryModel, CategoryDetailedResponse>();

        // product
        CreateMap<ProductModel, ProductShortResponse>();
        CreateMap<ProductModel, ProductDetailedResponse>();
        CreateMap<ProductStatsModel, ProductStatsResponse>();
        CreateMap<CreateProductRequest, CreateProductModel>();
        CreateMap<CreateProductModel, ProductShortResponse>();
        CreateMap<CreateProductModel, ProductDetailedResponse>();

        // purchase
        CreateMap<PurchaseModel, PurchaseShortResponse>();
        CreateMap<PurchaseModel, PurchaseDetailedResponse>();
        CreateMap<CreatePurchaseRequest, CreatePurchaseModel>();
        CreateMap<CreatePurchaseModel, PurchaseShortResponse>();
        CreateMap<CreatePurchaseModel, PurchaseDetailedResponse>();

        // download
        CreateMap<DownloadModel, DownloadDetailedResponse>();
        CreateMap<CreateDownloadRequest, CreateDownloadModel>();
        CreateMap<CreateDownloadModel, DownloadDetailedResponse>();
    }
}