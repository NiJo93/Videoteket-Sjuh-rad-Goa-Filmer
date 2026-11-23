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
        RentRepository rentRepository = new();
        MovieToRentRepository movieToRentRepository = new();

        InputService inputService = new();
        MovieService movieService = new(movieRepository, inputService, movieUnitRepository);
        CustomerService customerService = new(customerRepository, inputService);
        RentService rentService = new(rentRepository, customerRepository, inputService, movieRepository, movieUnitRepository, movieToRentRepository, movieService);
        
        UserInterface userInterface = new();
        Switcher switcher = new(userInterface, movieRepository, customerService, movieService, inputService, movieUnitRepository, rentService, rentRepository, movieToRentRepository);
    
        userInterface.MenuSwitch(switcher);
    }
}
