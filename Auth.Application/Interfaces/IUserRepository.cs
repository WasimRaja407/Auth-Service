using Auth.Application.Common;
using Auth.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<ApiResponse<object>> RegisterUserAsync(UserRegisterDto userDto);
    }
}
