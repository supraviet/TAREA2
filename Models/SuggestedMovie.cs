namespace Tarea_2.Models;

public class SuggestedMovie : Movie
{
    public DateTime SuggestedDate { get; set; } = DateTime.Now;
    public string? SuggesterName { get; set; }
}