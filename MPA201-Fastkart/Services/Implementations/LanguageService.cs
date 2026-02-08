using Microsoft.AspNetCore.Localization;
using Microsoft.VisualBasic;
using MPA201_Fastkart.Services.Abstractions;

namespace MPA201_Fastkart.Services.Implementations;

public class LanguageService(IHttpContextAccessor _contextAccessor) : ILanguageService
{
    public string GetCurrentCulture()
    {
        string selectedCulture = _contextAccessor.HttpContext?.Request.Cookies["_selectedLanguage"] ?? "az";

        return selectedCulture;
    }

    public void SelectCulture(string culture)//elchin
    {

        if (culture != "az" && culture != "en" && culture != "ru")
            culture = "az";


        if (!string.IsNullOrEmpty(culture))
        {
            _contextAccessor.HttpContext?.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTime.UtcNow.AddYears(1) }
                );

            _contextAccessor.HttpContext?.Response.Cookies.Append("_selectedLanguage", culture, new CookieOptions { Expires = DateTime.UtcNow.AddYears(1) });

        }
    }
}
