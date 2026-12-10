using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Model;

namespace OpenSale.Web.Extensions;

public static class HasFksExtension
{
    public static IQueryable<TSource> HasFks<TSource, TKey>(this IQueryable<TSource> source, List<Base> bases, Func<Base, (TKey, Guid)> factory)
    {
        if (bases.IsNullOrEmpty() || bases.Any(e => e.Id == Guid.Empty)) return source.Where(e => false);

        var expr = Expression.Parameter(typeof(TSource), "p");
        var result = bases 
            .Select(a => factory(a) switch {
                var (propertyType, id) =>
                    Expression.Lambda<Func<TSource, bool>>(
                        Expression.Equal(
                            Expression.Property(expr, $"{propertyType}"), 
                            Expression.Constant(id)), expr)
            })
            .Aggregate((a, b) =>  Expression.Lambda<Func<TSource, bool>>(Expression.AndAlso(a.Body, b.Body), expr));

        var method = typeof(Queryable).GetMethods().First(m => m.Name == "Where")
            .MakeGenericMethod(typeof(TSource));
        return (IQueryable<TSource>)method.Invoke(null, [source, result])!;
    }
}