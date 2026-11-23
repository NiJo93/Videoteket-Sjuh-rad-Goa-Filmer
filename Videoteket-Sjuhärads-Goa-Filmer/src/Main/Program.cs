using DB;
using Service;
using UI;

class Program
{
    private static void Main()
    {
        MovieRepository movieRepository = new();
        MovieUnitRepository movieUnitRepository = new();
        CustomerRepository customerRepository = new();

        InputService inputService = new();
        MovieService movieService = new(movieRepository, inputService, movieUnitRepository);
        CustomerService customerService = new(customerRepository, inputService);
        
        UserInterface userInterface = new();
        Switcher switcher = new(userInterface, movieRepository, customerService, movieService, inputService, movieUnitRepository);
    
        userInterface.MenuSwitch(switcher);
    }
}
