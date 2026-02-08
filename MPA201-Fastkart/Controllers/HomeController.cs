using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.Services.Abstractions;

namespace MPA201_Fastkart.Controllers
{
    public class HomeController(ILanguageService _languageService) : Controller
    {


        public IActionResult Index()
        {
            return View();
        }


        public IActionResult ChangeCulture(string culture)
        {
            _languageService.SelectCulture(culture);

            return RedirectToAction("Index");
        }


    }
}
