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
        ViewBag.Categories = _movieContext.Categories.ToList();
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

    public IActionResult Edit(int MovieId)
    {
        var recordToEdit = _movieContext.Movies.Single(x=>x.MovieId == MovieId);
        ViewBag.Categories = _movieContext.Categories.ToList();
        return View("EnterMovie", recordToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Movie updatedMovie)
    {
        _movieContext.Update(updatedMovie);
        _movieContext.SaveChanges();
        
        return RedirectToAction("MovieList");
    }

    public IActionResult Delete(int MovieId)
    {
        var recordToDelete = _movieContext.Movies.Single(x => x.MovieId == MovieId);
        return View(recordToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Movie recordToDelete)
    {
        _movieContext.Movies.Remove(recordToDelete);
        _movieContext.SaveChanges();
        return RedirectToAction("MovieList");
    }
    
    
}