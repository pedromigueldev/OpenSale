
using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using OpenSale.ERP.Services.Seeding;
using Xunit;

namespace OpenSale.ERP.Features.Cfops;

using ICfopService = IService<Cfop, CfopDto, CfopOptional, string>;

public class CfopsTest
{
    readonly CfopsController cfopsController;
    readonly ICfopService service;
    readonly string path = Path.Combine(AppContext.BaseDirectory, "Seed", "160314_Tabela_CFOP.xlsx") ?? throw new FileNotFoundException();
    readonly List<Cfop> Cfops;

    public CfopsTest() {
        Cfops = SeedService.GetCfopsFromPath(path);
        
        var factory = new TestDbContextFactory();

        using var db = factory.CreateDbContext();
        db.Cfops.AddRange(Cfops);
        db.SaveChanges();

        service = new CfopsService(factory);
        cfopsController = new CfopsController(service);
    }

    [Fact]
    public async Task GetCfopsOkay()
    {
        var result = await cfopsController.GetAll(new PageQuery<Cfop>(null, null, false, 1, 10));

        var okResult = Assert.IsType<PagedResponse<CfopDto>>(result.Value);
        var firstCfop = okResult.Items.First();

        Assert.Equal(Cfops.Min(static c => c.Id), firstCfop.Id);
        Assert.Equal(10, okResult.PageSize);
        Assert.Equal(Cfops.Count, okResult.Total);
    }

    [Fact]
    public async Task GetBankById() {

        var stub = (Cfops.Find(e => e.Id == Cfops.Min(static c => c.Id))?.ToDto()) ?? throw new NullReferenceException("Sutb shouldn't be null");
        var result1 = await cfopsController.GetById(stub.Id);
        var got_res = Assert.IsType<ActionResult<CfopDto>>(result1);
        var got = Assert.IsType<CfopDto>(got_res.Value);

        Assert.Equal(stub, got);
    }

}