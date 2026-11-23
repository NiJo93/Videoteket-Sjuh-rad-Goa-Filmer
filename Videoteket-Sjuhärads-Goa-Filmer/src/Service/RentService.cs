using DB;
using CORE;

namespace Service;

public class RentService
{
    private readonly RentRepository rentRepo;
    private readonly CustomerRepository customerRepo;
    private readonly InputService inputServe;
    private readonly MovieRepository movieRepo;
    private readonly MovieUnitRepository movieUnitRepo;
    private readonly MovieToRentRepository movieToRentRepo;
    private readonly MovieService movieServe;

    public RentService(RentRepository rentRepository, CustomerRepository customerRepository, InputService inputService, MovieRepository movieRepository, MovieUnitRepository movieUnitRepository, MovieToRentRepository movieToRentRepository, MovieService movieService)
    {
        rentRepo = rentRepository;
        customerRepo = customerRepository;
        inputServe = inputService;
        movieRepo = movieRepository;
        movieUnitRepo = movieUnitRepository;
        movieToRentRepo = movieToRentRepository;
        movieServe = movieService;
    }
    public void NewRent()
    {
        Rent newRent = new();
        int hyra = inputServe.GetRentInput(newRent);
        rentRepo.NewRent(newRent);
        movieServe.ListAvailableMovies();
        for (int i = 0; i < hyra; i++)
        {
            Console.WriteLine("Skriv in filmen du vill hyras Id!");    
            int movieId = int.Parse(Console.ReadLine());
            Movie movie = movieRepo.GetMovieById(movieId);
            MovieUnit movieUnit = movieUnitRepo.GetUnitCode(movie);    
            movieToRentRepo.AddToRent(newRent, movieUnit, movie);
            movieUnitRepo.MakeUnavailable(movieUnit);
        }
        Console.WriteLine("Tack för att ni hyrt filmer från oss Idag!");
    }
}