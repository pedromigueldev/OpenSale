
using Xunit;
using OpenSale.Domain.Model;
using System.Linq.Expressions;

namespace OpenSale.ERP.Interfaces;
public class PageQueryTest {
    [Theory]
    [InlineData(1, 10, 0)]
    [InlineData(2, 10, 10)]
    [InlineData(3, 25, 50)]
    [InlineData(5, 100, 400)]
    public void ToFilter_CalculatesOffsetFromPageAndPageSize(int page, int pageSize, int expectedOffset)
    {
        var filter = new PageQuery<City>(null, null, false, page, pageSize).ToFilter();

        Assert.Equal(expectedOffset, filter.Page);
        Assert.Equal(pageSize, filter.PageSize);
    }

    [Fact]
    public void ToFilter_PassesSearchAndDescThrough()
    {
        var filter = new PageQuery<City>("campinas", "CityName", true, 1, 20).ToFilter();

        Assert.Equal("campinas", filter.Search);
        Assert.True(filter.IsDesc);
    }

    [Fact]
    public void ToFilter_DefaultsToAscendingWithoutSearch()
    {
        var filter = new PageQuery<City>(null, null).ToFilter();

        Assert.False(filter.IsDesc);
        Assert.Null(filter.Search);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToFilter_WithoutSortBy_UsesDefaultExpression(string? sortBy)
    {
        var filter = new PageQuery<City>(null, sortBy).ToFilter();

        Assert.True(filter.Filter is Expression<Func<City, object>>);
        Assert.True(filter.SortBy is Expression<Func<City, object>>);
    }

    [Fact]
    public void ToFilter_WithSortBy_KeepsColumnNameAsString()
    {
        var filter = new PageQuery<City>(null, "CityName").ToFilter();

        Assert.True(filter.Filter is string);
    }

    [Fact]
    public void ToFilter_WithUnknownSortBy_SortByResolvesToError()
    {
        var filter = new PageQuery<City>(null, "ColumnThatDoesNotExist").ToFilter();
        Assert.True(filter.SortBy is string);
    }
}