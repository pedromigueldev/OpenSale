
namespace OpenSale.Web.Extensions;

public static class StringExt
{
    extension (string value)
    {
        public string TruncateWithEllipsis(int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;

            if (value.Length <= maxLength)
                return value;

            return string.Concat(value.AsSpan(0, maxLength - 3), "...");
        }

        public string FirstCharToUpper()
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty; // Handles null or empty strings safely
            }
            
            // Uppercase first char + append the rest of the string untouched
            return char.ToUpper(value[0]) + value.Substring(1); 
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
            
        return separatorIndex != -1 ? input[..separatorIndex] : input;
    }
}
