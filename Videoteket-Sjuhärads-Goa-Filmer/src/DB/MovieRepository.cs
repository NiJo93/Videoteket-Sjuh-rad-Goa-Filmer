using System.Data;
using MySql.Data.MySqlClient;
using Dapper;
using CORE;
using System.Runtime.ConstrainedExecution;

namespace DB;
public class MovieRepository : DbConnection
{
    
    public void AddMovie(Movie movie)
    {
        using IDbConnection connection = GetConnect();

        var sql = @"INSERT INTO Movie (Name, ReleaseDate, IsNew, Rating, CategoryId, MoviePriceId) 
                VALUES (@Name, @ReleaseDate, @IsNew, @Rating, @CategoryId, @MoviePriceId);";
        connection.Execute(sql, movie);
        movie.Id = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
        
         
    }
}