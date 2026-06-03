using Microsoft.Data.SqlClient;

namespace ExamPlanner.Web.Services;

public class SqlConnectionFactory
{
    private readonly IConfiguration _configuration;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SqlConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection bağlantı cümlesi bulunamadı.");
        }

        return new SqlConnection(connectionString);
    }
}
