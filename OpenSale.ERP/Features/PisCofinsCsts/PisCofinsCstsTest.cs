using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using OpenSale.ERP.Services.Seeding;
using Xunit;

namespace OpenSale.ERP.Features.PisCofinsCsts;

using IPisCofinsCstService = IService<PisCofinsCst, PisCofinsCstDto, PisCofinsCstOptional, string>;

public class PisCofinsCstsTest
{
    readonly PisCofinsCstsController _controller;
    readonly IPisCofinsCstService _service;
    readonly string path = Path.Combine(AppContext.BaseDirectory, "Seed", "TabelaBPisCofins.csv");
    readonly List<PisCofinsCst> _csts;

    public PisCofinsCstsTest()
    {
        _csts = SeedService.GetPisCofinsCstsFromPath(path);

        var factory = new TestDbContextFactory();

        using var db = factory.CreateDbContext();
        db.PisCofinsCsts.AddRange(_csts);
        db.SaveChanges();

        _service = new PisCofinsCstsService(factory);
        _controller = new PisCofinsCstsController(_service);
    }

    [Fact]
    public async Task GetPisCofinsCstsOkay()
    {
        var result = await _controller.GetAll(new PageQuery<PisCofinsCst>(null, "PisCofinsCstId", false, 1, 10));

        var okResult = Assert.IsType<PagedResponse<PisCofinsCstDto>>(result.Value);

        Assert.Equal("01", okResult.Items.First().PisCofinsCstId);
        Assert.Equal(10, okResult.Items.Count());
        Assert.Equal(_csts.Count, okResult.Total);
    }

    [Fact]
    public async Task GetPisCofinsCsts_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<PisCofinsCst>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.IsType<ProblemDetails>(objectResult.Value);
    }

    [Fact]
    public async Task GetPisCofinsCstById()
    {
        var result = await _controller.GetById("50");

        var got = Assert.IsType<PisCofinsCstDto>(result.Value);
        Assert.Equal(_csts.Single(e => e.PisCofinsCstId == "50").ToDto(), got);
        Assert.Equal(Domain.Common.PisCofinsCstType.Inbound, got.Type);
    }

    [Fact]
    public async Task GetPisCofinsCstById_WhenNotFound_ReturnsNotFound()
    {
        var result = await _controller.GetById("ZZ");

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("PisCofinsCst of code ZZ was not found", notFound.Value);
    }
}
