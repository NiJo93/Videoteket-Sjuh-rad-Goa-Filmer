using System.Data;
using MySql.Data.MySqlClient;
using Dapper;
using CORE;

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
    public IEnumerable<Movie> getMovies()
    {
        using IDbConnection connection = GetConnect();

        var sql = "SELECT * FROM Movie";
        List<Movie> movies = connection.Query<Movie>(sql).ToList();

        return movies;
    }
}