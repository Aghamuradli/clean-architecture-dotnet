using System.Globalization;
using System.Text.Json;
using CleanArchitecture.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;

namespace CleanArchitecture.Infrastructure.Services.Localization;

public sealed class JsonLocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _resources = new();

    public string this[string key] => Get(key);

    public JsonLocalizationService(IConfiguration configuration)
    {
        var supportedCultures =
            configuration.GetSection("SupportedCultures").Get<string[]>()
            ?? ["az"];

        foreach (var culture in supportedCultures)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Resources", $"{culture}.json");

            if (!File.Exists(path))
                continue;

            var json = File.ReadAllText(path);

            var values = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                         ?? new Dictionary<string, string>();

            _resources[culture] = values;
        }
    }

    public string Get(string key)
    {
        var culture = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
        return Get(key, culture);
    }

    public string Get(string key, string culture)
    {
        if (_resources.TryGetValue(culture, out var values) &&
            values.TryGetValue(key, out var message))
        {
            return message;
        }

        return $"[{key}]";
    }

    public string GetWithValues(string key, params object[] values)
    {
        var message = Get(key);
        return string.Format(message, values);
    }
}