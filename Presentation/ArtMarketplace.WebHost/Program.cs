using ArtMarketplace.Infrastructure.EntityFramework;
using ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
using ArtMarketplace.WebHost.Mapping;
using FluentValidation;
using FluentValidation.AspNetCore;
using Marketplace.Application.Services;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Application.Services.Mapping;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.Domain.Interfaces.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace ArtMarketplace.WebHost;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string for ApplicationDbContext is not configured.");
        }

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly("ArtMarketplace.Infrastructure.EntityFramework");
            }));

        builder.Services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));
        builder.Services.AddScoped<IArtistRepository, EfArtistRepository>();
        builder.Services.AddScoped<IBuyerRepository, EfBuyerRepository>();
        builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();
        builder.Services.AddScoped<IProductRepository, EfProductRepository>();
        builder.Services.AddScoped<IPurchaseRepository, EfPurchaseRepository>();
        builder.Services.AddScoped<IDownloadRepository, EfDownloadRepository>();

        builder.Services.AddScoped<IArtistsApplicationService, ArtistsApplicationService>();
        builder.Services.AddScoped<IBuyersApplicationService, BuyersApplicationService>();
        builder.Services.AddScoped<ICategoriesApplicationService, CategoriesApplicationService>();
        builder.Services.AddScoped<IProductsApplicationService, ProductsApplicationService>();
        builder.Services.AddScoped<IPurchasesApplicationService, PurchasesApplicationService>();
        builder.Services.AddScoped<IDownloadsApplicationService, DownloadsApplicationService>();

        builder.Services.AddAutoMapper(
            cfg => { },
            typeof(PresentationProfile).Assembly,
            typeof(ApplicationProfile).Assembly);

        builder.Services.AddValidatorsFromAssemblyContaining<Program>();
        builder.Services.AddFluentValidationAutoValidation();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "Marketplace API",
                Description = "API for digital marketplace (artists, products, purchases, downloads)."
            });
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        // app.MigrateDatabase<ApplicationDbContext>();

        app.Run();
    }
}