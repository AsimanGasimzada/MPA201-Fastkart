using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MPA201_Fastkart.Contexts;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.Resources;
using MPA201_Fastkart.Services.Abstractions;
using MPA201_Fastkart.ViewModels;
using System.Threading.Tasks;

namespace MPA201_Fastkart.Areas.Admin.Controllers;
[Area("Admin")]
public class CategoryController(AppDbContext _context, IMapper _mapper, ILanguageService _languageService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var selectedCulture = _languageService.GetCurrentCulture();

        var categories = await _context.Categories.Include(x => x.CategoryLanguages.Where(x => x.LanguageCode == selectedCulture)).ToListAsync();

        var vms = _mapper.Map<List<CategoryGetVM>>(categories);

        return View(vms);
    }


    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);


        var category = _mapper.Map<Category>(vm);

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }


    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
            throw new Exception(Resource.NotFoundException);


        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }


    public async Task<IActionResult> Update(int id)
    {
        var category = await _context.Categories
            .Include(x => x.CategoryLanguages)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
            throw new Exception(Resource.NotFoundException);

        var vm = _mapper.Map<CategoryUpdateVM>(category);

        return View(vm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(CategoryUpdateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);


        var category = await _context.Categories.Include(x => x.CategoryLanguages).FirstOrDefaultAsync(x => x.Id == vm.Id);

        if (category is null)
            throw new Exception(Resource.NotFoundException);

        category = _mapper.Map(vm, category);

        _context.Categories.Update(category);
        await _context.SaveChangesAsync();


        return RedirectToAction("Index");
    }


    //public async Task<IActionResult> Test()
    //{
    //    Language language = new()
    //    {
    //        Name="Azerbaijani",
    //        Code = "az" 
    //    };

    //    Language language1 = new()
    //    {
    //         Name="English",
    //         Code = "en"
    //    };


    //    Language language2 = new()
    //    {
    //        Name="Russian",
    //        Code = "ru"
    //    };
    //    await _context.Languages.AddRangeAsync(language,language1,language2);
    //    await _context.SaveChangesAsync();



    //    Category category = new()
    //    {
    //        CategoryLanguages = [
    //        new CategoryLanguage(){ LanguageCode = "en", Name = "Test EN" },
    //        new CategoryLanguage(){ LanguageCode = "az", Name = "Test AZ" },
    //        new CategoryLanguage(){ LanguageCode = "ru", Name = "Test RU" }



    //        ]
    //    };




    //    await _context.Categories.AddAsync(category) ;
    //    await _context.SaveChangesAsync();

    //    return Ok("Done");
    //}
}
