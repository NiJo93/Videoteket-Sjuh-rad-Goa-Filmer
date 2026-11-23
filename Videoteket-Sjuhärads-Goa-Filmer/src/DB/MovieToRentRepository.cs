using System.Data;
using CORE;
using Dapper;

namespace DB;

public class MovieToRentRepository : DbConnection
{
    public void AddToRent(Rent rent, MovieUnit movieUnit, Movie movie)
    {
        using IDbConnection connection = GetConnect();
        
        var sql = @"INSERT INTO MovieToRent(UnitCode, IsNew, RentDate, DueDate, RentId, MovieUnitId)
                        VALUES(@UnitCode, @IsNew, @RentDate, @DueDate, @RentId, @MovieUnitId)";

        DateOnly rentDate = DateOnly.FromDateTime(DateTime.Now);
        DateOnly dueDate;
        if (movie.IsNew)
        {
            dueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(2));    
        }
        else
        {
            dueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(4));
        }

        connection.Execute(sql, new {UnitCode = movieUnit.UnitCode, IsNew = movie.IsNew, RentDate = rentDate, DueDate = dueDate, RentId = rent.Id, MovieUnitId = movieUnit.Id}); 
        
    }
}
