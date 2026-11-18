using System.Data;
using System.Data.Common;
using MySql.Data.MySqlClient;
using Dapper;

public class MovieRepository : DbConnection
{
    
    public void AddMovie()
    {
        using IDbConnection connection =  DbConnection.GetConnect();

        Console.WriteLine("Vad heter filmen?");
        string name = Console.ReadLine();
        Console.WriteLine("När kom den ut?");
        DateOnly dateOnly = new DateOnly(Console.ReadLine());
        Console.WriteLine("Är filmen ny? true/false");
        bool isNew = Console.ReadLine();
        Console.WriteLine("Vad är det för åldersgräns?");
        int rating = Console.ReadLine();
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


        connection.Execute(@"INSERT INTO Movie (Name, ReleaseDate, IsNew, Rating, CategoryId, MoviePriceId) 
                VALUES (@Name, @ReleaseDate, @IsNew, @Rating, @CategoryId, @MoviePriceId);
    }
}