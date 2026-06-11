namespace CleanArchitecture.Application.Abstractions.Services;

public interface ILocalizationService
{
    string this[string key] { get; }

    string Get(string key);
    string Get(string key, string culture);
    string GetWithValues(string key, params object[] values);
}