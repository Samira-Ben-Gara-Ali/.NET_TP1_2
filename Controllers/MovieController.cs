using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;
//[Route("movies")]
public class MovieController : Controller
{
    private readonly ApplicationDbContext _context;

    public MovieController(ApplicationDbContext context)
    {
        _context = context;
    }
    //[Route("Index/{id}")]
  /**  public IActionResult Index(int id)
    {
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Customer 1" },
            new Customer { Id = 2, Name = "Customer 2" },
            new Customer { Id = 3, Name = "Customer 3" }
        };

        var customer = customers.SingleOrDefault(c => c.Id == id);

        if (customer == null)
        {
            return NotFound("Client introuvable !");
        }
        
        var movies = new List<Movie>
        {
            new Movie { Id = 1, Name = "Movie A" },
            new Movie { Id = 2, Name = "Movie B" },
            new Movie { Id = 3, Name = "Movie C" },
        };

        var viewModel = new MovieViewModel
        {
            customer = customer,
            movies = movies
        };

        return View("Index", viewModel);
    }**/

   /* [Route("list")]
    public IActionResult List()
    {
        var movies = _context.movies.ToList();
        
        //List<Movie> movies = new List<Movie>()
        //{
          //  new Movie { Id = 1, Name = "Movie 1" },
            //new Movie { Id = 2, Name = "Movie 2" },
            //new Movie { Id = 3, Name = "Movie 3" },
            //new Movie { Id = 4, Name = "Movie 4" },
        //};
        return View("Movies",movies);
    }
*/
   
    
    [Route("Movie/released/{year?}/{month?}")]
    public IActionResult ByRelease(int year, int month)
    {
        return Content("Date d'apparition: " + year + "/" + month);
    }
  
    //[Route("details/{id}")]
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movie = _context.movies.FirstOrDefault(m => m.Id == id);
           // List<Movie> movies = new List<Movie>()
           // {
               // new Movie { Id = 1, Name = "Movie 1" },
              //  new Movie { Id = 2, Name = "Movie 2" },
               // new Movie { Id = 3, Name = "Movie 3" },
               // new Movie { Id = 4, Name = "Movie 4" },
           // };
            
            //var movie = movies.SingleOrDefault(c => c.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View("Details",movie);
        }
        // [Route("edit/{id?}")]
        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movie = _context.movies.Find(id);        
            if (movie == null)
            {
                return NotFound();
            }
            return View("Edit", movie);
        }
        // POST: Movie/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movie movie)
        {
            var movieDb = _context.movies.Find(id);
            if (movieDb == null)
                return NotFound();

            movieDb.Name = movie.Name;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        

        
        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var movie = _context.movies.Find(id);        
            if (movie == null)
            {
                return NotFound();
            }
            return View("Delete", movie);
        }
        // POST: Movie/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _context.movies.Find(id);

            if (movie != null)
            {
                _context.movies.Remove(movie);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        

        public IActionResult Index(string sortOrder, int page = 1)
        {
            int pageSize = 5;

            ViewData["NameSortParam"] =
                string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            IQueryable<Movie> movies = _context.movies;

            movies = sortOrder switch
            {
                "name_desc" => movies.OrderByDescending(m => m.Name),
                _ => movies.OrderBy(m => m.Name)
            };

            var pagedMovies = movies
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] =
                (int)Math.Ceiling(movies.Count() / (double)pageSize);

            return View("Movies",pagedMovies);
        }




}