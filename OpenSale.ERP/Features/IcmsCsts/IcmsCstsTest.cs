using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using Xunit;

namespace OpenSale.ERP.Features.IcmsCsts;

using IIcmsCstsService = IService<Domain.Model.IcmsCst, IcmsCstDto, Domain.Model.IcmsCstOptional, string>;

public class IcmsCstsTest
{
    readonly IIcmsCstsService _service;
    readonly TestDbContextFactory _factory;
    readonly IcmsCstsController _controller;
    readonly List<Domain.Model.IcmsCst> fake_IcmsCsts = [.. Enumerable.Range(0, 9).Select(e => new Domain.Model.IcmsCst(e.ToString(), $"Origem {e}"))];

    public IcmsCstsTest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.IcmsCsts.AddRange(fake_IcmsCsts);
        db.SaveChanges();

        _service = new IcmsCstsService(_factory);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetIcmsCstsOkay()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.IcmsCst>(null, "IcmsCstId", false, 1, 5));

        var okResult = Assert.IsType<PagedResponse<IcmsCstDto>>(result.Value);
        var first = okResult.Items.First();

        Assert.Equal("0", first.IcmsCstId);
        Assert.Equal(5, okResult.Items.Count());
        Assert.Equal(5, okResult.PageSize);
        Assert.Equal(9, okResult.Total);
    }

    [Fact]
    public async Task GetIcmsCsts_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.IcmsCst>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);

        Assert.Equal("Column 'Something.Unreasonable' does not exist on IcmsCst", problemDetails.Detail);
    }

    [Fact]
    public async Task GetIcmsCstById()
    {
        var result = await _controller.GetById("3");

        var got = Assert.IsType<IcmsCstDto>(result.Value);
        Assert.Equal(new IcmsCstDto("3", "Origem 3"), got);
    }

    [Fact]
    public async Task GetIcmsCstById_WhenNotFound_ReturnsNotFound()
    {
        var result = await _controller.GetById("Z");

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("IcmsCst of code Z was not found", notFound.Value);
    }
}
