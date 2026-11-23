using CORE;

namespace Service;

public class InputService
{
    public void GetMovieInput(Movie movie)
    {
        Console.WriteLine("Vad heter filmen?");
        movie.Name  = Console.ReadLine();
        Console.WriteLine("När kom den ut? Exempel 1977, 05, 27");
        movie.ReleaseDate = DateOnly.Parse(Console.ReadLine());
        Console.WriteLine("Vad är det för åldersgräns?");
        movie.Rating = int.Parse(Console.ReadLine());
        Console.WriteLine("Vilken genre tillhör filmen?\n [1. Skräck] [2. Komedi] [3. Romantik] [4. Barn] [5. Äventyr] [6. Spänning][7. KriminalDrama]");
        movie.CategoryId = int.Parse(Console.ReadLine());
        Console.WriteLine("Vad kostar den att hyra ut? [1. 29kr][2. 49kr]");
        movie.MoviePriceId = int.Parse(Console.ReadLine());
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
    public int GetRentInput(Rent rent)
    {
        Console.WriteLine("Vad är ditt medlemsID?");
        rent.CustomerId = int.Parse(Console.ReadLine());
        Console.WriteLine("Hur många filmer vill du hyra?");
        int hyra = int.Parse(Console.ReadLine());

        return hyra;
    }
}