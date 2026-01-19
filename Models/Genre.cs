using System.ComponentModel.DataAnnotations.Schema;

namespace ASPCoreFirstApp.Models;

public class Genre
{
    public int Id { get; set; }
    [Column("GenreName")]
    public string Name { get; set; }
    
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}