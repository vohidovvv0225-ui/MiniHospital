using Npgsql;

namespace Infrastructure.Data;

public class Database
{
    private readonly string connectionString =
        "Host=localhost;Port=5434;Database=MiniHospital;Username=postgres;Password=0000";

    public NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(connectionString);
    }
}