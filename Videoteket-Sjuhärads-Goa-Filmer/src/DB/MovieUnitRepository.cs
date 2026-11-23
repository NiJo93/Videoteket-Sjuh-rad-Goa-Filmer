using System.Data;
using Dapper;
using CORE;

namespace DB;

public class MovieUnitRepository : DbConnection
{
    public void AddMovieUnit(Movie movie)
    {
        using IDbConnection connection = GetConnect();

        if (movie.IsNew)
        {
            for(int i = 0; i < 4; i++)
            {
                var sql = "INSERT INTO MovieUnit (UnitCode, MovieId) VALUES (@UnitCode, @MovieId)";
                connection.Execute(sql, new {UnitCode = GenerateUnitCode(), MovieId = movie.Id});
            }
        }
        else
        {
            for(int i = 0; i < 2; i++)
            {
                var sql = "INSERT INTO MovieUnit (UnitCode, MovieId) VALUES (@UnitCode, @MovieId)";
                connection.Execute(sql, new {UnitCode = GenerateUnitCode(), MovieId = movie.Id});   
            }
        }
                
            
    }
    public int GenerateUnitCode()
    {
        int randomCode = Random.Shared.Next(10000, 100000);
        return randomCode;
    }
    public MovieUnit GetUnitCode(Movie movie)
    {
        using IDbConnection connection = GetConnect();

        var sql = "SELECT * FROM MovieUnit JOIN Movie ON Movie.Id = MovieUnit.MovieId WHERE IsAvailable = 1 AND Movie.Id = @MovieId LIMIT 1";

        return connection.QuerySingle<MovieUnit>(sql, new {MovieId = movie.Id});
    }
    public void MakeUnavailable(MovieUnit movieUnit)
    {
        using IDbConnection connection = GetConnect();

        var sql = "UPDATE MovieUnit SET IsAvailable = FALSE WHERE UnitCode = @UnitCode";

        connection.Execute(sql, new {UnitCode = movieUnit.UnitCode});
    }
}