using Bookstore.Common.Constants;
using Bookstore.Common.Interfaces;
using Bookstore.DAL.Interfaces;
using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILoggerService _logger;

        public UserRepository(IDbConnectionFactory connectionFactory, ILoggerService logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public User? GetUserByEmail(string email)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpGetUserByEmail;

                var p = cmd.CreateParameter();
                p.ParameterName = "@Email";
                p.Value = email;
                cmd.Parameters.Add(p);

                if (conn.State != ConnectionState.Open) conn.Open();
                using var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    return new User
                    {
                        UserId = rdr["UserId"] != DBNull.Value ? Convert.ToInt32(rdr["UserId"]) : 0,
                        Username = rdr["Username"]?.ToString() ?? string.Empty,
                        Email = rdr["Email"]?.ToString() ?? string.Empty,
                        PasswordHash = rdr["PasswordHash"]?.ToString() ?? string.Empty,
                        Role = rdr["Role"]?.ToString() ?? "Customer",
                        CreatedAt = rdr["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(rdr["CreatedAt"]) : DateTime.UtcNow,
                        IsActive = rdr["IsActive"] != DBNull.Value ? Convert.ToBoolean(rdr["IsActive"]) : true
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetUserByEmail ({email})", ex);
                throw;
            }
        }

        //public int AddUser(User user)
        //{
        //    try
        //    {
        //        using var conn = _connectionFactory.CreateConnection();
        //        using var cmd = (SqlCommand)conn.CreateCommand();
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = StoredProcNames.SpAddUser;

        //        cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 150) { Value = user.Username });
        //        cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = user.Email });
        //        cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 500) { Value = user.PasswordHash });
        //        cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 50) { Value = user.Role });

        //        var outParam = new SqlParameter("@NewUserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //        cmd.Parameters.Add(outParam);

        //        if (conn.State != ConnectionState.Open) conn.Open();
        //        cmd.ExecuteNonQuery();

        //        return outParam.Value != DBNull.Value ? Convert.ToInt32(outParam.Value) : 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Error in AddUser", ex);
        //        throw;
        //    }
        //}

        public int AddUser(User user)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = (SqlCommand)conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpAddUser;

                cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 150) { Value = user.Username });
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = user.Email });
                cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 500) { Value = user.PasswordHash });
                cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 50) { Value = user.Role });

                var outParam = new SqlParameter("@NewUserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();

                var newId = outParam.Value != DBNull.Value ? Convert.ToInt32(outParam.Value) : 0;
                return newId;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in AddUser", ex);
                throw;
            }
        }


        //public int AddUser(User user)
        //{
        //    try
        //    {
        //        using var conn = _connectionFactory.CreateConnection();
        //        using var cmd = (SqlCommand)conn.CreateCommand();
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = StoredProcNames.SpAddUser;

        //        cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 150) { Value = user.Username });
        //        cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = user.Email });
        //        cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 500) { Value = user.PasswordHash });
        //        cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 50) { Value = user.Role });

        //        if (conn.State != ConnectionState.Open) conn.Open();
        //        var scalar = cmd.ExecuteScalar(); // expects SP ends with "SELECT SCOPE_IDENTITY()"
        //        if (scalar != null && int.TryParse(scalar.ToString(), out var newId)) return newId;
        //        return 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Error in AddUser", ex);
        //        throw;
        //    }
        //}

        //public User? AuthenticateUser(string email, string passwordHash)
        //{
        //    try
        //    {
        //        using var conn = _connectionFactory.CreateConnection();
        //        using var cmd = conn.CreateCommand();
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = StoredProcNames.SpAuthenticateUser;

        //        var pEmail = cmd.CreateParameter();
        //        pEmail.ParameterName = "@Email";
        //        pEmail.Value = email;
        //        cmd.Parameters.Add(pEmail);

        //        var pHash = cmd.CreateParameter();
        //        pHash.ParameterName = "@PasswordHash";
        //        pHash.Value = passwordHash;
        //        cmd.Parameters.Add(pHash);

        //        if (conn.State != ConnectionState.Open) conn.Open();
        //        using var rdr = cmd.ExecuteReader();
        //        if (rdr.Read())
        //        {
        //            return new User
        //            {
        //                UserId = rdr["UserId"] != DBNull.Value ? Convert.ToInt32(rdr["UserId"]) : 0,
        //                Username = rdr["Username"]?.ToString() ?? string.Empty,
        //                Email = rdr["Email"]?.ToString() ?? string.Empty,
        //                PasswordHash = rdr["PasswordHash"]?.ToString() ?? string.Empty,
        //                Role = rdr["Role"]?.ToString() ?? "Customer",
        //                CreatedAt = rdr["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(rdr["CreatedAt"]) : DateTime.UtcNow,
        //                IsActive = rdr["IsActive"] != DBNull.Value ? Convert.ToBoolean(rdr["IsActive"]) : true
        //            };
        //        }

        //        return null;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in AuthenticateUser ({email})", ex);
        //        throw;
        //    }
        //}

        public User? AuthenticateUser(string email, string passwordHash)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpAuthenticateUser;

                var pEmail = cmd.CreateParameter();
                pEmail.ParameterName = "@Email";
                pEmail.Value = email;
                cmd.Parameters.Add(pEmail);

                var pHash = cmd.CreateParameter();
                pHash.ParameterName = "@PasswordHash";
                pHash.Value = passwordHash;
                cmd.Parameters.Add(pHash);

                if (conn.State != ConnectionState.Open) conn.Open();
                using var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    return MapUser(rdr);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AuthenticateUser ({email})", ex);
                throw;
            }
        }

        private static User MapUser(IDataRecord rdr)
        {
            return new User
            {
                UserId = rdr["UserId"] != DBNull.Value ? Convert.ToInt32(rdr["UserId"]) : 0,
                Username = rdr["Username"]?.ToString() ?? string.Empty,
                Email = rdr["Email"]?.ToString() ?? string.Empty,
                PasswordHash = rdr["PasswordHash"]?.ToString() ?? string.Empty,
                Role = rdr["Role"]?.ToString() ?? "Customer",
                CreatedAt = rdr["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(rdr["CreatedAt"]) : DateTime.UtcNow,
                IsActive = rdr["IsActive"] != DBNull.Value ? Convert.ToBoolean(rdr["IsActive"]) : true
            };
        }

    }
}
