using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using Xunit;

namespace OpenSale.ERP.Features.TableA;

using ITableAService = IService<Domain.Model.TableA, TableADto, Domain.Model.TableAOptional, string>;

public class TableATest
{
    readonly ITableAService _service;
    readonly TestDbContextFactory _factory;
    readonly TableAController _controller;
    readonly List<Domain.Model.TableA> fake_TableAs = [.. Enumerable.Range(0, 9).Select(e => new Domain.Model.TableA(e.ToString(), $"Origem {e}"))];

    public TableATest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.TableAs.AddRange(fake_TableAs);
        db.SaveChanges();

        _service = new TableAService(_factory);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetTableAsOkay()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.TableA>(null, "TableAId", false, 1, 5));

        var okResult = Assert.IsType<PagedResponse<TableADto>>(result.Value);
        var first = okResult.Items.First();

        Assert.Equal("0", first.TableAId);
        Assert.Equal(5, okResult.Items.Count());
        Assert.Equal(5, okResult.PageSize);
        Assert.Equal(9, okResult.Total);
    }

    [Fact]
    public async Task GetTableAs_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.TableA>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);

        Assert.Equal("Column 'Something.Unreasonable' does not exist on TableA", problemDetails.Detail);
    }

    [Fact]
    public async Task GetTableAById()
    {
        var result = await _controller.GetById("3");

        var got = Assert.IsType<TableADto>(result.Value);
        Assert.Equal(new TableADto("3", "Origem 3"), got);
    }

    [Fact]
    public async Task GetTableAById_WhenNotFound_ReturnsNotFound()
    {
        var result = await _controller.GetById("Z");

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("TableA of code Z was not found", notFound.Value);
    }
}
