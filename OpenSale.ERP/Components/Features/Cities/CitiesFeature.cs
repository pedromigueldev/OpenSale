using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Components.Features.Cities;

public static class CitiesFeature
{
    public static IServiceCollection AddCitiesFeature(this IServiceCollection services) =>
        services.AddScoped<IService<City, CityDto, CityOptional>, CitiesService>();
}
