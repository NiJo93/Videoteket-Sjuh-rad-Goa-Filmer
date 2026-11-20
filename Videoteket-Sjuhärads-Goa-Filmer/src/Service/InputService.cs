using CORE;

namespace Service;

public class InputService
{
    public void GetMovieInput(Movie movie)
    {
        Console.WriteLine("Vad heter filmen?");
        movie.Name  = Console.ReadLine();
        Console.WriteLine("När kom den ut?");
        movie.ReleaseDate = DateOnly.Parse(Console.ReadLine());
        Console.WriteLine("Vad är det för åldersgräns?");
        movie.Rating = int.Parse(Console.ReadLine());
        Console.WriteLine("Vilken genre tillhör filmen?");
        movie.CategoryId = int.Parse(Console.ReadLine());
        if (movie.IsNew)
        {
            movie.CategoryId = 1;
        }
        else
        {
            movie.CategoryId = 2;
        }
    }

    public void GetCustomerInput(Customer customer)
    {
        Console.Write("Name: ");
        customer.Name = (Console.ReadLine() ?? "").Trim();

        Console.Write("Email: ");
        customer.Email = (Console.ReadLine() ?? "").Trim();

        Console.Write("Phone number: ");
        customer.PhoneNumber = (Console.ReadLine() ?? "").Trim();
    }
}