using System.Text;
using System.Text.RegularExpressions;

namespace eShop.Common.Utils;

public static class PaginationUtils
{
    public static int CalculateTotalPages(int totalCount, int pageSize)
    {
        return (int)Math.Ceiling(totalCount / (double)pageSize);
    }

    public static int CalculatePageIndex(int pageNumber, int pageSize)
    {
        return pageNumber > 0 ? pageNumber - 1 : 0;
    }
}

public static class StringExtensions
{
    public static bool IsNullOrWhiteSpace(this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static string ToSnakeCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var startUnderscores = Regex.Match(input, @"^_+");
        return startUnderscores + Regex.Replace(input, @"([a-z](?=[A-Z])|[A-Z](?=[A-Z][a-z]))", "$1_").ToLower();
    }
}
