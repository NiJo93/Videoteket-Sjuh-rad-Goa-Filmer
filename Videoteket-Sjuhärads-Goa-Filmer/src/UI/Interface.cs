using System.Security.Cryptography.X509Certificates;
using CORE;
using Service;

namespace UI;

public class UserInterface()
{
    public void MenuSwitch(Switcher switcher)
    {
        switcher.MenuSwitch();
        switcher.MovieSwitch();
        switcher.RentSwitch();
    }
    public void StartMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]FilmMeny");
        Console.WriteLine("[2]KundMeny");
        Console.WriteLine("[3]HyrMeny");
        Console.WriteLine("[0]Avsluta Programmet");
       
    }
    public void MovieMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]Lägg Till Ny Film");
        Console.WriteLine("[2]Lista Alla Filmer");
        Console.WriteLine("[0]Gå Tillbaka Till Huvudmenyn");
    }

    public void CustomerMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]Lägg Till Ny Kund ");
        Console.WriteLine("[0]Gå Tillbaka Till Huvudmenyn");
    }
    public void RentMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]Hyr Filmer");
        Console.WriteLine("[0]Gå Tillbaka Till Huvudmenyn");
    }
}