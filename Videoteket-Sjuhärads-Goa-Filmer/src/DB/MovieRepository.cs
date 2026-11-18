using System.Data;
using System.Data.Common;
using MySql.Data.MySqlClient;
using Dapper;
using CORE;
public class MovieRepository : DbConnection
{
    
    public void AddMovie()
    {
        using IDbConnection connection = ;  

        Console.WriteLine("Vad heter filmen?");
        string name = Console.ReadLine();
        Console.WriteLine("När kom den ut?");
        DateTime dateTime = new DateTime(int.Parse(Console.ReadLine()));
        Console.WriteLine("Är filmen ny? j/n");
        string input = Console.ReadLine();
        bool isNew;
        if(input == "j")
        {
            isNew = true;
        }
        else
        {
            isNew = false;
        }
        Console.WriteLine("Vad är det för åldersgräns?");
        int rating = int.Parse(Console.ReadLine());
        Console.WriteLine("Vilken genre tillhör filmen?");
        int categoryId = int.Parse(Console.ReadLine());
        int moviePriceId;
        if (isNew)
        {
            moviePriceId = 1;
        }
        else
        {
            moviePriceId = 2;
        }


        var sql = @"INSERT INTO Movie (Name, ReleaseDate, IsNew, Rating, CategoryId, MoviePriceId) 
                VALUES (@Name, @ReleaseDate, @IsNew, @Rating, @CategoryId, @MoviePriceId
                new {Name = }
                );
    }
}