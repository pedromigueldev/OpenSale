using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Features.Banks;
using OpenSale.ERP.Features.Cities;
using OpenSale.ERP.Features.States;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features;

public static class FeaturesExtensions
{
    public static IServiceCollection AddFeatures(this IServiceCollection services) {

        services.AddScoped<IService<Bank, BankDto, BankOptional, string>, BanksService>();
        services.AddScoped<IService<City, CityDto, CityOptional, CityId>, CitiesService>();
        services.AddScoped<IService<State, StateDto, StateOptional, StateId>, StatesService>();
        services.AddScoped<IService<Domain.Model.TableA, TableADto, TableAOptional, string>, TableA.TableAService>();
        services.AddScoped<IService<Domain.Model.TableB, TableBDto, TableBOptional, string>, TableB.TableBService>();

        return services;
    }
}
