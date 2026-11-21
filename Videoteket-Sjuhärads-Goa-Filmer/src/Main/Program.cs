using DB;
using Service;
using UI;

class Program
{
    private static void Main()
    {
        MovieRepository movieRepository = new();
        MovieUnitRepository movieUnitRepository = new();

        InputService inputService = new();
        MovieService movieService = new(movieRepository, inputService, movieUnitRepository);
        
        UserInterface userInterface = new();
        Switcher switcher = new(userInterface, movieRepository, movieService, inputService, movieUnitRepository);
    
        userInterface.MenuSwitch(switcher);
    }
}
