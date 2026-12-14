using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using Xunit;

namespace OpenSale.ERP.Features.TableB;

using ITableBService = IService<Domain.Model.TableB, TableBDto, Domain.Model.TableBOptional, string>;

public class TableBTest
{
    readonly ITableBService _service;
    readonly TestDbContextFactory _factory;
    readonly TableBController _controller;
    readonly List<Domain.Model.TableB> fake_TableBs = [.. Enumerable.Range(0, 9).Select(e => new Domain.Model.TableB(e.ToString(), $"Origem {e}"))];

    public TableBTest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.TableBs.AddRange(fake_TableBs);
        db.SaveChanges();

        _service = new TableBService(_factory);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetTableBsOkay()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.TableB>(null, "TableBId", false, 1, 5));

        var okResult = Assert.IsType<PagedResponse<TableBDto>>(result.Value);
        var first = okResult.Items.First();

        Assert.Equal("0", first.TableBId);
        Assert.Equal(5, okResult.Items.Count());
        Assert.Equal(5, okResult.PageSize);
        Assert.Equal(9, okResult.Total);
    }

    [Fact]
    public async Task GetTableBs_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<Domain.Model.TableB>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);

        Assert.Equal("Column 'Something.Unreasonable' does not exist on TableB", problemDetails.Detail);
    }

    [Fact]
    public async Task GetTableBById()
    {
        var result = await _controller.GetById("3");

        var got = Assert.IsType<TableBDto>(result.Value);
        Assert.Equal(new TableBDto("3", "Origem 3"), got);
    }

    [Fact]
    public async Task GetTableBById_WhenNotFound_ReturnsNotFound()
    {
        var result = await _controller.GetById("Z");

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("TableB of code Z was not found", notFound.Value);
    }
}
