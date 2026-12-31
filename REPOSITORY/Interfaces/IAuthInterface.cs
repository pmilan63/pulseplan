using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using REPOSITORY.Models;

namespace REPOSITORY.Interfaces
{
    public interface IAuthInterface
    {
        Task<bool> EmailExistsAsync(string email);
        Task<int> RegisterAsync(t_User user);
        Task<t_User?> GetUserByEmailAsync(string email);
    }
}