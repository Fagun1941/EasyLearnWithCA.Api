using EasyLearnWithCA.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Application.Interfaces
{
    public interface IAdminRepository
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<List<ApplicationUser>> GetAlTeacherAsync();
        Task AddAdminRoleAsync(ApplicationUser user);
        Task RemoveAdminRoleAsync(ApplicationUser user);
        Task<ApplicationUser?> FindByIdAsync(string userId);
        Task UpdateUserAsync(ApplicationUser user);
        Task AddTeacherRoleAsync(ApplicationUser user);
        Task<bool> IsInRoleAsync(ApplicationUser user, string role);
        Task DeletedUser(ApplicationUser user);
        Task RejectTeacher(ApplicationUser user);
        Task AddStudentRoleAsync(ApplicationUser user);

    }
}
