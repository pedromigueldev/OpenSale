using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using Xunit;

namespace OpenSale.ERP.Features.Banks;

public class BanksTest
{
    readonly IService<Bank, BankDto, BankOptional, string> _service;
    readonly TestDbContextFactory _factory;
    readonly BanksController _controller;
    readonly List<Bank> fake_Banks = [.. Enumerable.Range(1, 99).Select(e => new Bank([], $"Bank {e}", e.ToString()))];

    public BanksTest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.Banks.AddRange(fake_Banks);
        db.SaveChanges();

        _service = new BanksService(_factory);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetBanksOkay()
    {
        var result = await _controller.GetAll(new PageQuery<Bank>(null, null, false, 1, 10));

        var okResult = Assert.IsType<PagedResponse<BankDto>>(result.Value);
        var firstBank = okResult.Items.First();

        Assert.Equal("1", firstBank.Code);
        Assert.Equal(10, okResult.PageSize);
        Assert.Equal(99, okResult.Total);
    }

    [Fact]
    public async Task GetBanks_WhenServiceReturnsError_ReturnsProblem()
    {
        var result = await _controller.GetAll(new PageQuery<Bank>(null, "Something.Unreasonable", false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        
        Assert.Equal("Column 'Something.Unreasonable' does not exist on Bank", problemDetails.Detail);
    }

    [Fact]
    public async Task GetBankById() {
        
        var stub = BankDto.Create([], "Banco do Brasil", "001");

        Assert.True(stub is BankDto);
        var bank = stub.Unwrap();
        
        var result = await _controller.Create(bank);
        var created_res = Assert.IsType<CreatedAtActionResult>(result.Result);
        var created = Assert.IsType<BankDto>(created_res.Value);
        
        var result1 = await _controller.GetById(created.Code);
        var got_res = Assert.IsType<ActionResult<BankDto>>(result1);
        var got = Assert.IsType<BankDto>(got_res.Value);

        Assert.Equal(bank, got);
    }

    [Fact]
    public async Task DeleteBank() {
        var stub = BankDto.Create([], "Banco do Brasil", "001");

        Assert.True(stub is BankDto);
        var bank = stub.Unwrap();
        
        var result = await _controller.Create(bank);
        var created_res = Assert.IsType<CreatedAtActionResult>(result.Result);
        var created = Assert.IsType<BankDto>(created_res.Value);

        _ = await _controller.Delete(created.Code);
        
        var result2 = await _controller.GetById(created.Code);
        Assert.IsType<NotFoundObjectResult>(result2.Result);
    }

    [Fact]
    public async Task BankPartialUpdate() {
        var stub = BankDto.Create([], "Banco do Brasil", "001");

        Assert.True(stub is BankDto);
        var bank = stub.Unwrap();
        
        var result = await _controller.Create(bank);
        var created_res = Assert.IsType<CreatedAtActionResult>(result.Result);
        var created = Assert.IsType<BankDto>(created_res.Value);

        var stub_optional = new BankOptional()
        {
            Name = new SmartCtor.Monadics.Option<SmartCtor.Monadics.Option<string>>("Banco 999")
        };

        var result1 = await _controller.Update("001", stub_optional);
        var patched_res = Assert.IsType<OkObjectResult>(result1);
        var patched = Assert.IsType<BankDto>(patched_res.Value);

        Assert.NotEqual(bank.Name, patched.Name);
        Assert.Equal(bank, patched with { Name = bank.Name } );
    }
}
