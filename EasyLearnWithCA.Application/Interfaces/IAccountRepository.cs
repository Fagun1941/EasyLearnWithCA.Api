using EasyLearnWithCA.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Repository.IRepository
{
    public interface IAccountRepository
    {
        Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password);
        Task<SignInResult> PasswordSignInAsync(string email, string password);
        Task SignOutAsync();
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<IList<string>> GetUserRolesAsync(ApplicationUser user);
        Task<ApplicationUser?> GetUserByIdAsync(string id);
    }
}
