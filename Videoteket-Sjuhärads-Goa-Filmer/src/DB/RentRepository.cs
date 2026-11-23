using System.Data;
using CORE;
using Dapper;

namespace DB;

public class RentRepository : DbConnection
{
    public void NewRent(Rent rent)
    {
        using IDbConnection connection = GetConnect();

        var sql = @"INSERT INTO Rent(CustomerId)
                    VALUES (@CustomerId)";
        connection.Execute(sql, rent);

        rent.Id = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
    }
}