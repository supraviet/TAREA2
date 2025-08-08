using Microsoft.AspNetCore.Mvc;
using Tarea_2.Models;
using System.Collections.Generic;
using System.Linq;

namespace Tarea_2.Controllers;

public class MoviesController : Controller
{
    private static readonly List<Movie> _movies = new()
    {
        new() { Id = 1, Title = "The Shawshank Redemption", Year = 1994, Genre = "Drama", Director = "Frank Darabont", Description = "Two imprisoned men bond over a number of years..." },
        new() { Id = 2, Title = "The Godfather", Year = 1972, Genre = "Crime", Director = "Francis Ford Coppola", Description = "The aging patriarch of an organized crime dynasty..." },
        new() { Id = 3, Title = "The Dark Knight", Year = 2008, Genre = "Action", Director = "Christopher Nolan", Description = "When the menace known as the Joker wreaks havoc..." },
        new() { Id = 4, Title = "Inception", Year = 2010, Genre = "Sci-Fi", Director = "Christopher Nolan", Description = "A thief who steals corporate secrets..." }
    };

    private static readonly List<SuggestedMovie> _suggestedMovies = new();

    public IActionResult Index()
    {
        return View(_movies);
    }

    [HttpGet("Movies/Category/{category}")]
    public IActionResult Category(string category)
    {
        var movies = _movies
            .Where(m => m.Genre.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
            
        if (movies.Count == 0)
            return RedirectToAction("Index");
            
        ViewBag.Category = category;
        return View(movies);
    }

    [HttpGet("Movies/Suggest")]
    public IActionResult Suggest()
    {
        return View();
    }

    [HttpPost("Movies/Suggest")]
    public IActionResult Suggest(SuggestedMovie movie)
    {
        if (!ModelState.IsValid)
            return View(movie);
            
        movie.Id = _suggestedMovies.Count > 0 ? _suggestedMovies.Max(m => m.Id) + 1 : 1;
        _suggestedMovies.Add(movie);
        
        return RedirectToAction("ThankYou");
    }

    [HttpGet("Movies/ThankYou")]
    public IActionResult ThankYou()
    {
        return View();
    }
}