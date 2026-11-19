using DB;
using CORE;
using Service;

namespace service;

public class MovieService
{
    private readonly MovieRepository movieRepo;
    private readonly inputService input;
    private readonly MovieUnitRepository movieUnitRepo;

    public MovieService(MovieRepository movieRepository, inputService inputservice)
    {
        movieRepo = movieRepository;
        input = inputservice;
    }
    public void AddMovie()
    {
        Movie newMovie = new();
        input.GetMovieInput(newMovie);
        movieRepo.AddMovie(newMovie);
        movieUnitRepo.AddMovieUnit(newMovie);
    }
}