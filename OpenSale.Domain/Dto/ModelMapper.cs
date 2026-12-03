using System.ComponentModel.DataAnnotations;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

public static partial class ModelMapper
{
    public static T? Collect<T>(
        this Result<T, List<ValidationResult>> result,
        List<ValidationResult> errors,
        HashSet<string> failed,
        string member)
        where T : class
        => result.Match<T?>(
            ok => ok,
            err =>
            {
                errors.AddRange(err);
                failed.Add(member);
                return null;
            });

    public static Result<T, List<ValidationResult>> Combine<T>(
        Result<T, List<ValidationResult>> result,
        List<ValidationResult> errors,
        HashSet<string> failed)
        where T : notnull
    {
        if (errors.Count == 0) return result;

        if (result is List<ValidationResult> own)
            errors.AddRange(own.Where(e => !e.MemberNames.Any(failed.Contains)));

        return errors;
    }
}
