
using FilmLibrary;
using FilmLibrary.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class CategoryController: ControllerBase {
    private readonly FilmLibraryContext catnddatbas;

    public CategoryController (FilmLibraryContext catnddatbas){
        this.catnddatbas = catnddatbas;
    }
    [HttpGet]
    public IEnumerable<Category> GetCategories () {
        var Option = catnddatbas.Category.ToList();
        return Option; 

    }
    [HttpPost]
    public IActionResult CreateCategory (Category creation)
    {
        var category = new Category
        {
            Id = creation.Id,
            Name = creation.Name,
            BirthDate = creation.BirthDate
        };
        catnddatbas.Category.Add(category);
        catnddatbas.SaveChanges();
        return CreatedAtAction(nameof(GetCategories), new
        {
            id = category.Id
        }, category);
}
    
}


