using EasyLearnWithCA.Application.Interfaces;
using EasyLearnWithCA.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Infrastructure.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminRepository(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            try
            {
                return await _userManager.Users.ToListAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching all users");
                throw;
            }
        }

        public async Task<List<ApplicationUser>> GetAlTeacherAsync()
        {
            try
            {
                return await _userManager.Users
                    .Where(n => n.IsTeacherApproved)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching all teachers");
                throw;
            }
        }

        public async Task AddAdminRoleAsync(ApplicationUser user)
        {
            try
            {
                if (user != null && !await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error adding Admin role to user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task RemoveAdminRoleAsync(ApplicationUser user)
        {
            try
            {
                if (user != null && await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    await _userManager.RemoveFromRoleAsync(user, "Admin");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error removing Admin role from user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task<ApplicationUser?> FindByIdAsync(string userId)
        {
            try
            {
                return await _userManager.FindByIdAsync(userId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error finding user by Id={UserId}", userId);
                throw;
            }
        }

        public async Task UpdateUserAsync(ApplicationUser user)
        {
            try
            {
                await _userManager.UpdateAsync(user);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task RejectTeacher(ApplicationUser user)
        {
            try
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Any())
                    await _userManager.RemoveFromRolesAsync(user, roles);

                await _userManager.AddToRoleAsync(user, "Student");
                await _userManager.UpdateAsync(user);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error rejecting teacher role for user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task AddTeacherRoleAsync(ApplicationUser user)
        {
            try
            {
                if (!await _userManager.IsInRoleAsync(user, "Teacher"))
                {
                    await _userManager.AddToRoleAsync(user, "Teacher");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error adding Teacher role to user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task AddStudentRoleAsync(ApplicationUser user)
        {
            try
            {
                if (!await _userManager.IsInRoleAsync(user, "Student"))
                {
                    await _userManager.AddToRoleAsync(user, "Student");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error adding Student role to user {UserName}", user?.UserName);
                throw;
            }
        }

        public async Task<bool> IsInRoleAsync(ApplicationUser user, string role)
        {
            try
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Any())
                    await _userManager.RemoveFromRolesAsync(user, roles);

                return await _userManager.IsInRoleAsync(user, role);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error checking role {Role} for user {UserName}", role, user?.UserName);
                throw;
            }
        }

        public async Task DeletedUser(ApplicationUser user)
        {
            try
            {
                await _userManager.DeleteAsync(user);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting user {UserName}", user?.UserName);
                throw;
            }
        }
    }
}
