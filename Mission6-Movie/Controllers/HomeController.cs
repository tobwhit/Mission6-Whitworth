using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6_Movie.Models;

namespace Mission6_Movie.Controllers;

public class HomeController : Controller
{
    private MovieContext _movieContext;
    public HomeController(MovieContext movieContext)
    {
        _movieContext= movieContext;
    }
    
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult KnowJoel()
    {
        return View();
    }

    public IActionResult EnterMovie()
    {
        return View();
    }

    [HttpPost]
    public IActionResult EnterMovie(Movie response)
    {
        _movieContext.Add(response);
        _movieContext.SaveChanges();
        return View("Confirmation");
    }

    public IActionResult MovieList()
    {
        var movies = _movieContext.Movies.Include(x =>x.Category).ToList();
        return View(movies);
    }
    
}