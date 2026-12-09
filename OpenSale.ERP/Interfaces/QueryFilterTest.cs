using System.Linq.Expressions;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using Xunit;

namespace OpenSale.ERP.Tests;

public class QueryFilterTest
{
    private static readonly City SampleCity = new(new CityId(1234567), new StateId(35), "São Paulo", "Campinas", new State(new StateId(35), "São Paulo", "SP"));

    private static QueryFilter<City> Create(Filter<City> filter) => new(null, 0, 10, filter);

    private static object? Select(QueryFilter<City> filter, City city)
    {
        Assert.True(filter.SortBy is Expression<Func<City, object>>);
        var expr = filter.SortBy is Expression<Func<City, object>> e
            ? e
            : throw new InvalidOperationException();
        return expr.Compile()(city);
    }

    [Fact]
    public void SortBy_WithExpressionFilter_ReturnsSameExpression()
    {
        Expression<Func<City, object>> expression = c => c.CityName;

        var filter = Create(expression);

        Assert.True(filter.SortBy is Expression<Func<City, object>> some && ReferenceEquals(some, expression));
    }

    [Fact]
    public void SortBy_WithStringProperty_BuildsSelectorForReferenceType()
    {
        var filter = Create("CityName");
        Assert.Equal("Campinas", Select(filter, SampleCity));
    }

    [Fact]
    public void SortBy_WithStringProperty_BuildsSelectorForStrongId()
    {
        var filter = Create("CityCode");
        Assert.Equal(new CityId(1234567), Select(filter, SampleCity));
    }

    [Fact]
    public void SortBy_WithStringProperty_BuildsSelectorForStateStrongId()
    {
        var filter = Create("FederalUnityCode");
        Assert.Equal(new StateId(35), Select(filter, SampleCity));
    }

    [Fact]
    public void SortBy_WithNestedPath_BuildsSelectorThroughNavigation()
    {
        var filter = Create("State.UnityShortName");
        Assert.Equal("SP", Select(filter, SampleCity));
    }

    [Fact]
    public void SortBy_IgnoresEmptySegments()
    {
        var filter = Create("State..UnityShortName");
        Assert.Equal("SP", Select(filter, SampleCity));
    }

    [Fact]
    public void SortBy_IsCaseInsensitive()
    {
        // Expression.PropertyOrField binds ignoring case
        var filter = Create("cityname");
        Assert.Equal("Campinas", Select(filter, SampleCity));
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    public void SortBy_WithOnlySeparators_ReturnsColumnNeedsToBeDefined(string path)
    {
        var filter = Create(path);
        Assert.True(filter.SortBy is string message && message == "Column needs to be defined");
    }

    [Theory]
    [InlineData("ColumnThatDoesNotExist")]
    [InlineData("State.Nope")]
    [InlineData("CityName.Nope")]
    [InlineData("City; DROP TABLE Cities")] //SQL injecton
    [InlineData("   ")]
    public void SortBy_WithUnknownColumn_ReturnsDoesNotExistError(string path)
    {
        var filter = Create(path);

        Assert.True(filter.SortBy is string message
            && message == $"Column '{path}' does not exist on {nameof(City)}");
    }

    [Fact]
    public void Constructor_DefaultsIsDescToFalse()
    {
        var filter = new QueryFilter<City>("x", 0, 10, "CityName");
        Assert.False(filter.IsDesc);
    }

    [Fact]
    public void SortBy_CalledTwice_ReturnsEquivalentResults()
    {
        var filter = Create("CityName");
        Assert.Equal(Select(filter, SampleCity), Select(filter, SampleCity));
    }
}