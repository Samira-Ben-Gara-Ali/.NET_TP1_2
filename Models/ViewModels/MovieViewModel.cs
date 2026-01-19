using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.ViewModels;

public class MovieViewModel
{ 
    public Customer customer { get; set; }
    public List<Movie> movies { get; set; }
}