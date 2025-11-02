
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
    [HttpPut("{id}")]
    public IActionResult UpdateCategory(int ID, Category upcat) {
        if (ID!=upcat.Id) {
            return BadRequest();
        }
        var existCat = catnddatbas.Category.Find(ID);
        if (existCat==null) {
            return NotFound();
        }
        existCat.Name = upcat.Name;
        existCat.BirthDate = upcat.BirthDate;
        catnddatbas.SaveChanges();
        return NoContent();
    }
    [HttpDelete("{id}")]
    public IActionResult DeleteCategory(int ID) {
        var findObject = catnddatbas.Category.Find(ID);
        if (findObject == null) {
            return NotFound();
        }
        catnddatbas.Category.Remove(findObject);
        catnddatbas.SaveChanges();
        return NoContent();

    }

}




