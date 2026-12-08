using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Components.Features.States;

public static class StatesFeature
{
    public static IServiceCollection AddStatesFeature(this IServiceCollection services) =>
        services.AddScoped<IService<State, StateDto, StateOptional>, StatesService>();
}
