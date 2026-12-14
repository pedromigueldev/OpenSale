using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using Xunit;

namespace OpenSale.ERP.Features.IcmsOrigins;

using IIcmsOriginsService = IService<Domain.Model.IcmsOrigin, IcmsOriginDto, Domain.Model.IcmsOriginOptional, string>;

public class IcmsOriginsTest
{
    readonly IIcmsOriginsService _service;
    readonly TestDbContextFactory _factory;
    readonly IcmsOriginsController _controller;
    readonly List<Domain.Model.IcmsOrigin> fake_IcmsOrigins = [.. Enumerable.Range(0, 9).Select(e => new Domain.Model.IcmsOrigin(e.ToString(), $"Origem {e}"))];

    public IcmsOriginsTest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.IcmsOrigins.AddRange(fake_IcmsOrigins);
        db.SaveChanges();

        _service = new IcmsOriginsService(_factory);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetIcmsOriginsOkay()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.IcmsOrigin>(null, "IcmsOriginId", false, 1, 5));

        var okResult = Assert.IsType<PagedResponse<IcmsOriginDto>>(result.Value);
        var first = okResult.Items.First();

        Assert.Equal("0", first.IcmsOriginId);
        Assert.Equal(5, okResult.Items.Count());
        Assert.Equal(5, okResult.PageSize);
        Assert.Equal(9, okResult.Total);
    }

    [Fact]
    public async Task GetIcmsOrigins_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.IcmsOrigin>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);

        Assert.Equal("Column 'Something.Unreasonable' does not exist on IcmsOrigin", problemDetails.Detail);
    }

    [Fact]
    public async Task GetIcmsOriginById()
    {
        var result = await _controller.GetById("3");

        var got = Assert.IsType<IcmsOriginDto>(result.Value);
        Assert.Equal(new IcmsOriginDto("3", "Origem 3"), got);
    }

    [Fact]
    public async Task GetIcmsOriginById_WhenNotFound_ReturnsNotFound()
    {
        var result = await _controller.GetById("Z");

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("IcmsOrigin of code Z was not found", notFound.Value);
    }
}
