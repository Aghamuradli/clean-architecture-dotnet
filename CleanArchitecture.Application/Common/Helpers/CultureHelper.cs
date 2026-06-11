using System.Globalization;

namespace CleanArchitecture.Application.Common.Helpers;

public static class CultureHelper
{
    public static string GetCultureLanguageName()
    {
        return CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
    }
}