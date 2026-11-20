using System.Data;
using Dapper;
using CORE;

namespace DB;

public class CustomerRepository : DbConnection
{
  

    // Adds one customer and puts the new Id back on the object.
    public void AddCustomer(Customer customer)
    {
        using IDbConnection connection = GetConnect();

        var sql = @"INSERT INTO Customers (Name, Email, PhoneNumber)
                    VALUES (@Name, @Email, @PhoneNumber);";
        connection.Execute(sql, customer);
        customer.Id = (int)connection.QuerySingle<long>("SELECT last_insert_rowid();");
    }
}