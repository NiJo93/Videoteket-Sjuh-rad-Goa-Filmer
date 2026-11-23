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
    }
    public void StartMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]MovieMenu");
        Console.WriteLine("[2]CustomerMenu");
        Console.WriteLine("[0]Avsluta Programmet");
       
    }
    public void MovieMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]Add New Movie");
        Console.WriteLine("[2]List All Movies");
        Console.WriteLine("[0]Gå Tillbaka Till Huvudmenyn");
    }

    public void CustomerMenu()
    {
        Console.WriteLine("Sjuhärads Goa Filmer");
        Console.WriteLine("[1]Add New Customer");
        Console.WriteLine("[0]Gå Tillbaka Till Huvudmenyn");
    }
}