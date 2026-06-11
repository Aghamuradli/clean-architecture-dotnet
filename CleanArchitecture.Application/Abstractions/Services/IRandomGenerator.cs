namespace CleanArchitecture.Application.Abstractions.Services;

public interface IRandomGenerator
{
    int GetInt(int start, int end);
}