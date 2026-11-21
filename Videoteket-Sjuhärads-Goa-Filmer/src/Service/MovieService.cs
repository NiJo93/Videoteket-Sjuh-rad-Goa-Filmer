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
}