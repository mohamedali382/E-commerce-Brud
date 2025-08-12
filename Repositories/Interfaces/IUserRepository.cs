using Brud_Application.Server.Models.Entities;
using System.Threading.Tasks;

namespace Brud_Application.Server.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<Users> GetByEmailAsync(string email);
        Task AddAsync(Users user);
    }
}