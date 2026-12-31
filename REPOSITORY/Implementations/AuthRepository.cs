using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using REPOSITORY.Interfaces;
using Npgsql;
using REPOSITORY.Models;

namespace REPOSITORY.Implementations
{
    public class AuthRepository : IAuthInterface
    {
        private readonly NpgsqlConnection _connection;

        public AuthRepository(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        #region  Checked EmailExistsAsync
        public async Task<bool> EmailExistsAsync(string email)
        {
            const string sql = @"SELECT EXISTS(SELECT 1 FROM t_users WHERE LOWER(c_email) = LOWER(@email));";

            try
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                await using var cmd = new NpgsqlCommand(sql, _connection);
                cmd.Parameters.AddWithValue("@email", email.Trim());

                var result = await cmd.ExecuteScalarAsync();
                return result is bool exists && exists;
            }
            finally
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    await _connection.CloseAsync();
                }
            }
        }

        #endregion

        #region Register User
        public async Task<int> RegisterAsync(t_User user)
        {
            const string sql = @"INSERT INTO t_users (c_fullname,c_email,c_passwordhash)
                                VALUES (@fullname, @email, @passwordhash)
                                RETURNING c_userid;";
            try
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }
                await using var cmd = new NpgsqlCommand(sql, _connection);

                var fullName = (user.c_fullname ?? string.Empty).Trim();
                var email = (user.c_email ?? string.Empty).Trim().ToLowerInvariant();
                var passwordHash = user.c_passwordhash ?? string.Empty;

                cmd.Parameters.AddWithValue("@fullname", fullName);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@passwordhash", passwordHash);

                var id = await cmd.ExecuteScalarAsync();
                return id == null || id == DBNull.Value ? 0 : Convert.ToInt32(id);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                return -1; // Email already exists
            }
            finally
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    await _connection.CloseAsync();
                }
            }
        }
        #endregion

        #region Get User By Email

        public async Task<t_User?> GetUserByEmailAsync(string email)
        {
            const string sql = @"SELECT c_userid,c_fullname,c_email,c_passwordhash,c_createdate,c_updatedate
                                FROM t_users
                                WHERE LOWER(c_email) = LOWER(@email)
                                LIMIT 1;";
            try
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                await using var cmd = new NpgsqlCommand(sql, _connection);
                cmd.Parameters.AddWithValue("@email", email.Trim());

                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    return null;
                }
                return new t_User
                {
                    c_userid = reader.GetInt32(0),
                    c_fullname = reader.GetString(1),
                    c_email = reader.GetString(2),
                    c_passwordhash = reader.GetString(3),
                    c_createdate = reader.GetDateTime(4),
                    c_updatedate = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                };
            }
            finally
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    await _connection.CloseAsync();
                }
            }
        }
        #endregion
    }
}


