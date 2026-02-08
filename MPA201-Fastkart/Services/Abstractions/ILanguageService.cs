namespace MPA201_Fastkart.Services.Abstractions;

public interface ILanguageService
{
    void SelectCulture(string culture);
    string GetCurrentCulture();
}
