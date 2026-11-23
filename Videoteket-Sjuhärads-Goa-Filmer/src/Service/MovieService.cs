using DB;
using CORE;

namespace Service;

public class MovieService
{
    private readonly MovieRepository movieRepo;
    private readonly InputService input;
    private readonly MovieUnitRepository movieUnitRepo;

    public MovieService(MovieRepository movieRepository, InputService inputservice, MovieUnitRepository movieUnitRepository)
    {
        movieRepo = movieRepository;
        input = inputservice;
        movieUnitRepo = movieUnitRepository;
    }
    public void AddMovie()
    {
        Movie newMovie = new();
        input.GetMovieInput(newMovie);
        movieRepo.AddMovie(newMovie);
        movieUnitRepo.AddMovieUnit(newMovie);
    }
    public void ListMovies()
    {
        IEnumerable<Movie> movieList = movieRepo.getMovies();
        foreach(var v in movieList)
        {
            Console.WriteLine($"{v.Id} {v.Name} {v.CategoryId} {v.MoviePriceId} {v.Rating}");
        }
    }
    public void ListAvailableMovies()
    {
        IEnumerable<Movie> availableMovies = movieRepo.getAvailableMovies();
        foreach(var v in availableMovies)
        {
            Console.WriteLine($"Id[{v.Id}] {v.Name}");
        }
    }
    
    
}