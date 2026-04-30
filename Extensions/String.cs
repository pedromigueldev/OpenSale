
namespace OpenSale.Extensions;

public static class StringExt
{
    extension (string value)
    {
        public string TruncateWithEllipsis(int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;

            if (value.Length <= maxLength)
                return value;

            return value.Substring(0, maxLength - 3) + "...";
        }
    }
}