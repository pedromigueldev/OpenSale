using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;
using Xunit;

namespace OpenSale.ERP.Features.Cities;

using ICitiesService = IService<City, CityDto, CityOptional, CityId>;

public class CitiesTest
{
    readonly Mock<ICitiesService> _mock_cities_service;
    readonly CitiesController _controller;

    public CitiesTest()
    {
        _mock_cities_service = new();
        _controller = new(_mock_cities_service.Object);
    }

    [Fact]
    public async Task GetCitiesOkay()
    {
        var fake_states = Enumerable.Range(1, 99)
            .Select(e => new State(new StateId(e), $"State number {e:D2}", $"{e:D2}"));

        var fake_cities = fake_states
            .Select((e, i) => new CityDto(e.FederalUnityCode, e.UnityShortName, new CityId(e.FederalUnityCode.Key * 100000 + i), $"C {i}", e.ToDto()))
            .ToList();

        Result<(IEnumerable<CityDto>, int), ErrorDomain> serviceResponse = (fake_cities.Take(10), fake_cities.Count);

        _mock_cities_service
            .Setup(e => e.GetAllAsync(It.IsAny<QueryFilter<City>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResponse);

        var result = await _controller.GetAll(new PageQuery<City>(null, null, false, 1, 10));

        var okResult = Assert.IsType<PagedResponse<CityDto>>(result.Value);
        var firstCity = okResult.Items.First();

        Assert.Equal(new CityId(100000), firstCity.CityCode);
        Assert.Equal(10, okResult.PageSize);
        Assert.Equal(99, okResult.Total);
    }

    [Fact]
    public async Task GetCities_WhenServiceReturnsError_ReturnsProblem()
    {
        Result<(IEnumerable<CityDto>, int), ErrorDomain> errorResponse = new ErrorDomain("ERR_DB", "Database error");

        _mock_cities_service
            .Setup(e => e.GetAllAsync(It.IsAny<QueryFilter<City>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(errorResponse);

        var result = await _controller.GetAll(new PageQuery<City>(null, null, false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("Database error", problemDetails.Detail);
    }
}
