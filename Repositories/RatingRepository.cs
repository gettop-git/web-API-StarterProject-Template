using System.Data;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Repositories
{
    public class RatingRepository : IRatingRepository
    {
        private readonly string _connectionString;

        public RatingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("school");
        }

        public async Task AddRating(Rating rating)
        {
            string query = @"INSERT INTO RATING
                (HOST, METHOD, [PATH], REFERER, USER_AGENT, Record_Date)
                VALUES (@Host, @Method, @Path, @Referer, @UserAgent, @RecordDate)";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@Host", SqlDbType.NVarChar, 50).Value = (object)rating.Host ?? DBNull.Value;
            command.Parameters.Add("@Method", SqlDbType.NChar, 10).Value = (object)rating.Method ?? DBNull.Value;
            command.Parameters.Add("@Path", SqlDbType.NVarChar, 50).Value = (object)rating.Path ?? DBNull.Value;
            command.Parameters.Add("@Referer", SqlDbType.NVarChar, 100).Value = (object)rating.Referer ?? DBNull.Value;
            command.Parameters.Add("@UserAgent", SqlDbType.NVarChar, -1).Value = (object)rating.UserAgent ?? DBNull.Value;
            command.Parameters.Add("@RecordDate", SqlDbType.DateTime).Value = (object)rating.RecordDate ?? DBNull.Value;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}