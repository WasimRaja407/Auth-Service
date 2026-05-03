using Auth.Application.Common;
using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Auth.Infrastructure.Repositories
{

    public class UserRepository : IUserRepository
    {
        private readonly string _connString;
        public UserRepository(IConfiguration config)
        {
            _connString = config.GetConnectionString("DefaultConnection")!;
        }

        public async Task<ApiResponse<object>> RegisterUserAsync(UserRegisterDto dto)
        {
            using var conn = new SqlConnection(_connString);

            // English: Prepare parameters for Stored Procedure
            var param = new DynamicParameters();
            param.Add("FirstName", dto.FirstName);
            param.Add("LastName", dto.LastName);
            param.Add("Email", dto.Email);
            param.Add("MobileNo", dto.MobileNo);
            param.Add("PasswordHash", dto.Password);
            param.Add("RoleName", dto.RoleName);

            // English: Output parameters to capture DB response
            param.Add("DBResponseCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
            param.Add("DBMessage", dbType: DbType.String, size: 150, direction: ParameterDirection.Output);

            // English: Execute the SP
            await conn.ExecuteAsync("sp_RegisterUser", param, commandType: CommandType.StoredProcedure);

            // English: Retrieve values from output parameters
            int responseCode = param.Get<int>("DBResponseCode");
            string dbMessage = param.Get<string>("DBMessage");

            // English: Handle success and failure using If-Else
            if (responseCode == 1)
            {
                // Success case (Status 200)
                return ApiResponse<object>.Success(new { Email = dto.Email }, dbMessage);
            }
            else if (responseCode == 0)
            {
                // Conflict case (Status 409 - Email already exists)
                return ApiResponse<object>.Failure(dbMessage, 409);
            }
            else
            {
                // General error case (Status 500)
                return ApiResponse<object>.Failure(dbMessage, 500);
            }
        }
    }

}
