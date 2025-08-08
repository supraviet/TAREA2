namespace Tarea_2.Models;

public class Movie
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public required string Genre { get; set; }
    public required string Director { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; } 
    public double Rating { get; set; } = 3.5; 
}