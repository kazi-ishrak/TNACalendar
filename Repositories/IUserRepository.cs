using System;
using System.Threading.Tasks;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}