using Brud_Application.Server.Models.Entities;
using System.Threading.Tasks;

namespace Brud_Application.Server.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Task<Accounts> GetByUsernameAsync(string username);
        Task AddAsync(Accounts account);
    }
}