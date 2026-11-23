using DB;
using Service;

namespace UI;

public class Switcher
{
    private readonly UserInterface ui;
    private readonly MovieRepository movieRepo;
    private readonly MovieService movieServe;
    private readonly InputService inputServe;
    private readonly CustomerService customerServe;//new
    private readonly RentService rentServe;
    private readonly RentRepository rentRepo;
    private readonly MovieToRentRepository movieToRentRepo;


    public Switcher(UserInterface userInterface, MovieRepository movieRepository, CustomerService customerService, MovieService movieService, InputService inputService, MovieUnitRepository movieUnitRepository, RentService rentService, RentRepository rentRepository, MovieToRentRepository movieToRentRepository)
    {
        ui = userInterface;
        movieRepo = movieRepository;
        movieServe = movieService;
        inputServe = inputService;
        customerServe = customerService; //new
        rentServe = rentService;
        rentRepo = rentRepository;
        movieToRentRepo = movieToRentRepository;
    }

    public void MenuSwitch()
    {
        bool menu = true;
        while (menu)
        {
            Console.WriteLine("Skriv in ditt menyval 1-2");
            ui.StartMenu();
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    MovieSwitch();
                    break;
                case 2: // Customer
                    CustomerSwitch();
                    break;
                case 3:
                    RentSwitch();
                    break;
                case 0:
                    menu = false;
                    break;
                default:
                    Console.WriteLine("Ej giltigt, var god försök igen");
                    break;
            }
        }
    }

    public void MovieSwitch()
    {
        ui.MovieMenu();
        Console.WriteLine("Skriv in ditt menyval 0-3");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                movieServe.AddMovie();
                break;
            case 2:
                movieServe.ListMovies();
                break;
            case 0:
                break;
            default:
                Console.WriteLine("Ej giltigt, var god försök igen");
                break;
        }
    }



    public void CustomerSwitch()
    {
        ui.CustomerMenu();
        Console.WriteLine("Skriv in ditt menyval 0-1");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                customerServe.AddCustomer();
                break;
            case 0:
                break;
            default:
                Console.WriteLine("Ej giltigt, var god försök igen");
                break;
        }
    }
    public void RentSwitch()
    {
        ui.RentMenu();
        Console.WriteLine("Skriv in ditt menyval 0-1");
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                rentServe.NewRent();
                break;
            case 0:
                break;
            default:
                Console.WriteLine("Ogiltigt Alternativ!");
                break;
        }
    }
}