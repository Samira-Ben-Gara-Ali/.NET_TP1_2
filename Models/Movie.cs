namespace ASPCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; }
    // Clé étrangère
    public int GenreId { get; set; }

    // Navigation
    public Genre Genre { get; set; } = null!;
}