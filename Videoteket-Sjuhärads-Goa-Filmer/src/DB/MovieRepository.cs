using System.Data;
using MySql.Data.MySqlClient;
using Dapper;
using CORE;
using System.Runtime.ConstrainedExecution;

namespace DB;
public class MovieRepository : DbConnection
{
    
    public void AddMovie()
    {
        using IDbConnection connection = GetConnect();
        Movie addMovie = new Movie(); 

        Console.WriteLine("Vad heter filmen?");
        addMovie.Name  = Console.ReadLine();
        Console.WriteLine("När kom den ut?");
        addMovie.ReleaseDate = DateOnly.Parse(Console.ReadLine());
        Console.WriteLine("Är filmen ny? j/n");
        Console.WriteLine("Vad är det för åldersgräns?");
        addMovie.Rating = int.Parse(Console.ReadLine());
        Console.WriteLine("Vilken genre tillhör filmen?");
        addMovie.CategoryId = int.Parse(Console.ReadLine());
        if (addMovie.IsNew)
        {
            addMovie.CategoryId = 1;
        }
        else
        {
            addMovie.CategoryId = 2;
        }


        var sql = @"INSERT INTO Movie (Name, ReleaseDate, IsNew, Rating, CategoryId, MoviePriceId) 
                VALUES (@Name, @ReleaseDate, @IsNew, @Rating, @CategoryId, @MoviePriceId);";
        connection.Execute(sql, addMovie);
         
    }
}