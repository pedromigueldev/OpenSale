
using System.Linq.Expressions;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Common;

public readonly union Filter<TSource>(Expression<Func<TSource, object>>, string);
public record  QueryFilter<TSource>(string? Search, int Page, int PageSize, Filter<TSource> Filter, bool IsDesc = false)
{
    public Result<Expression<Func<TSource, object>>, string> SortBy
    {
        get
        {
            if (Filter is Expression<Func<TSource, object>> some)
                return some;

            var path = (string)Filter.Value;
            var column = path.Split(".", StringSplitOptions.RemoveEmptyEntries);

            if (column.Length == 0)
                return "Column needs to be defined";

            try
            {
                var param = Expression.Parameter(typeof(TSource), "param");

                Expression body = column.Aggregate((Expression)param, Expression.PropertyOrField);

                var convertedBody = Expression.Convert(body, typeof(object));
                return Expression.Lambda<Func<TSource, object>>(convertedBody, param);
            }
            catch (ArgumentException)
            {
                return $"Column '{path}' does not exist on {typeof(TSource).Name}";
            }
        }
    }
}


// public static class QueryFilterExt
// {
//     public static IOrderedQueryable<TModel> SortByField<TModel>(this IQueryable<TModel> entity, string Column, bool IsDesc = false)
//     {
//         if (string.IsNullOrWhiteSpace(Column)) throw new InvalidDataException("Column needs to be defined");

//         var param = Expression.Parameter(typeof(TModel), "param");
//         var property = Expression.PropertyOrField(param, Column);
//         var selector = Expression.Lambda(property, param);

//         string methodName = IsDesc ? "OrderByDescending" : "OrderBy";

//         var method = typeof(Queryable).GetMethods()
//             .First(m => m.Name == methodName && m.GetParameters().Length == 2)
//             .MakeGenericMethod(typeof(TModel), property.Type);

//         return (IOrderedQueryable<TModel>)method.Invoke(null, [entity, selector])!;
//     }
// }