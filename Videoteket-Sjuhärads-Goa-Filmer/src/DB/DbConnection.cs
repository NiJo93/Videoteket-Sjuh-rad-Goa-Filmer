public abstract class DbConnection
{
    private readonly string connectionString;

    public DbConnection()
    {
        connectionString = File.ReadLines("connectionstring.txt");
    }
    protected IDbConnection GetConnect()
    {
        return new MySqlConnect(connectionString);
    }
}