
using FilmLibrary;
using FilmLibrary.Entities;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class CategoryController {
    private readonly FilmLibraryContext catnddatbas;

    public CategoryController (FilmLibraryContext catnddatbas){
        this.catnddatbas = catnddatbas;
    }
    [HttpGet]
    public IEnumerable<Category> GetCategories () {
        var Option = catnddatbas.Category.ToList();
        return Option; 

    }

}


