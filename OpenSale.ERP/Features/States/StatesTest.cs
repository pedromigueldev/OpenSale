using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;
using Xunit;

namespace OpenSale.ERP.Features.States;

using IStatesService = IService<State, StateDto, StateOptional, StateId>;

public class StatesTest
{
    readonly Mock<IStatesService> _mock_states_service;
    readonly StatesController _controller;

    public StatesTest()
    {
        _mock_states_service = new();
        _controller = new(_mock_states_service.Object);
    }

    [Fact]
    public async Task GetStatesOkay()
    {
        var fake_states = Enumerable.Range(1, 99)
            .Select(e => new State(new StateId(e), $"State number {e:D2}", $"{e:D2}"))
            .Select(ModelMapper.ToDto)
            .ToList();

        Result<(IEnumerable<StateDto>, int), ErrorDomain> serviceResponse = (fake_states.Take(10), fake_states.Count);

        _mock_states_service
            .Setup(e => e.GetAllAsync(It.IsAny<QueryFilter<State>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResponse);

        var result = await _controller.GetAll(new PageQuery<State>(null, null, false, 1, 10));

        var okResult = Assert.IsType<PagedResponse<StateDto>>(result.Value);
        var firstState = okResult.Items.First();

        Assert.Equal(new StateId(1), firstState.FederalUnityCode);
        Assert.Equal(10, okResult.PageSize);
        Assert.Equal(99, okResult.Total);
    }

    [Fact]
    public async Task GetStates_WhenServiceReturnsError_ReturnsProblem()
    {
        Result<(IEnumerable<StateDto>, int), ErrorDomain> errorResponse = new ErrorDomain("ERR_DB", "Database error");

        _mock_states_service
            .Setup(e => e.GetAllAsync(It.IsAny<QueryFilter<State>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(errorResponse);

        var result = await _controller.GetAll(new PageQuery<State>(null, null, false, 1, 10));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("Database error", problemDetails.Detail);
    }

    [Fact]
    public async Task GetStateById_PassesStrongIdToService()
    {
        var state = new StateDto(new StateId(35), "São Paulo", "SP");
        Result<StateDto, ErrorDomain> serviceResponse = state;

        _mock_states_service
            .Setup(e => e.GetByIdAsync(new StateId(35), It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResponse);

        var result = await _controller.GetById(35);

        Assert.Equal(state, result.Value);
        _mock_states_service.Verify(e => e.GetByIdAsync(new StateId(35), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetStateById_WhenServiceReturnsError_ReturnsNotFound()
    {
        Result<StateDto, ErrorDomain> errorResponse = new ErrorDomain("State.GetByIdAsync", "State of code 50 was not found");

        _mock_states_service
            .Setup(e => e.GetByIdAsync(It.IsAny<StateId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(errorResponse);

        var result = await _controller.GetById(50);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("State of code 50 was not found", notFound.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task GetStateById_WithInvalidCode_ReturnsBadRequestWithoutCallingService(int code)
    {
        var result = await _controller.GetById(code);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        _mock_states_service.Verify(e => e.GetByIdAsync(It.IsAny<StateId>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
