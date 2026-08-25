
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

public static class StringMeth
{
    public static string GetFirstWord(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        int separatorIndex = input.IndexOf(" - ");
        if (separatorIndex == -1)
            separatorIndex = input.IndexOf(", ");
        if (separatorIndex == -1)
            separatorIndex = input.IndexOf(" – ");
            
        return separatorIndex != -1 ? input.Substring(0, separatorIndex) : input;
    }
}
