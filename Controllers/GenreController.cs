namespace ASPCoreFirstApp.Controllers;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;


public class GenreController: Controller
{
    private readonly ApplicationDbContext _db;
    public GenreController(ApplicationDbContext db)

    {
        _db = db;
    }
    public IActionResult Index()
    {
        var genres = _db.genres.ToList();
        return View(genres);
    }
    public IActionResult Create()

    {
        return View();
    }
    [HttpPost]

    [ValidateAntiForgeryToken]
    public IActionResult Create(Genre genre)

    {

        _db.genres.Add(genre);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));

    }
}