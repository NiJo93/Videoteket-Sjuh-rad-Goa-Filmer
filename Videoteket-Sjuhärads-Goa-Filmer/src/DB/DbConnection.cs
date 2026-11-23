using System.Data;
using MySql.Data.MySqlClient;

namespace DB;
public abstract class DbConnection
{
    private readonly string connectionString;

    public DbConnection()
    {
        connectionString = File.ReadLines(@"c:\connectionstring.txt").First();
    }
    protected IDbConnection GetConnect()
    {
        return new MySqlConnection(connectionString);
    }
}