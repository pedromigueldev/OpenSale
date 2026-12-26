using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Features.Banks;
using OpenSale.ERP.Features.Cfops;
using OpenSale.ERP.Features.Cities;
using OpenSale.ERP.Features.IcmsCsts;
using OpenSale.ERP.Features.IcmsOrigins;
using OpenSale.ERP.Features.PisCofinsCsts;
using OpenSale.ERP.Features.States;
using OpenSale.ERP.Features.Products;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features;

public static class FeaturesExtensions
{
    public static IServiceCollection AddFeatures(this IServiceCollection services) {

        services.AddScoped<IService<Bank, BankDto, BankOptional, string>, BanksService>();
        services.AddScoped<IService<City, CityDto, CityOptional, CityId>, CitiesService>();
        services.AddScoped<IService<State, StateDto, StateOptional, StateId>, StatesService>();
        services.AddScoped<IService<IcmsOrigin, IcmsOriginDto, IcmsOriginOptional, string>, IcmsOriginsService>();
        services.AddScoped<IService<IcmsCst, IcmsCstDto, IcmsCstOptional, string>, IcmsCstsService>();
        services.AddScoped<IService<Cfop, CfopDto, CfopOptional, string>, CfopsService>();
        services.AddScoped<IService<PisCofinsCst, PisCofinsCstDto, PisCofinsCstOptional, string>, PisCofinsCstsService>();
        services.AddScoped<IService<Product, ProductDto, ProductOptional, int>, ProductsService>();

        return services;
    }
}
