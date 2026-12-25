using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using REPOSITORY.Interfaces;
using Npgsql;

namespace REPOSITORY.Implementations
{
    public class HealthRepository : IHealthRepository
    {
        private readonly NpgsqlConnection _connection;

        public HealthRepository(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        #region CheckDatabaseConnectionAsync

        public async Task<bool> CheckDatabaseConnectionAsync()
        {
            try
            {
                await _connection.OpenAsync();
                using(var cmd = new NpgsqlCommand("SELECT 1", _connection))
                {
                    var result = await cmd.ExecuteScalarAsync();
                    return result != null;
                }
            }
            catch (Exception e) 
            {
                Console.WriteLine($"Database connection check failed: {e.Message}");
                return false;
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        #endregion 
    }
}