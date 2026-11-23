using DB;
using Service;

namespace UI;

public class Switcher
{
    private readonly UserInterface ui;
    private readonly MovieRepository movieRepo;
    private readonly MovieService movieServe;
    private readonly InputService inputServe;

    public Switcher(UserInterface userInterface, MovieRepository movieRepository, MovieService movieService, InputService inputService, MovieUnitRepository movieUnitRepository)
    {
        ui = userInterface;
        movieRepo = movieRepository;
        movieServe = movieService;
        inputServe = inputService;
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
                    MovieSwitch();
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
                return;
            default:
                Console.WriteLine("Ej giltigt, var god försök igen");
                break;
        }
    }
}