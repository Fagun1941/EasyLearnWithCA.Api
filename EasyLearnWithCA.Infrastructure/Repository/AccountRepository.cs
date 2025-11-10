using EasyLearnWithCA.Repository.IRepository;
using EasyLearnWithCA.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Serilog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Repository.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountRepository(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string password)
        {
            try
            {
                return await _userManager.CreateAsync(user, password);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error registering user with Email={Email}", user.Email);
                throw;
            }
        }

        public async Task<SignInResult> PasswordSignInAsync(string email, string password)
        {
            try
            {
                return await _signInManager.PasswordSignInAsync(email, password, false, lockoutOnFailure: false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error signing in user with Email={Email}", email);
                throw;
            }
        }

        public async Task SignOutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error signing out user");
                throw;
            }
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            try
            {
                return await _userManager.FindByEmailAsync(email);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching user by Email={Email}", email);
                throw;
            }
        }

        public async Task<IList<string>> GetUserRolesAsync(ApplicationUser user)
        {
            try
            {
                return await _userManager.GetRolesAsync(user);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching roles for user Id={UserId}", user.Id);
                throw;
            }
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        {
            try
            {
                return await _userManager.FindByIdAsync(id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching user by Id={UserId}", id);
                throw;
            }
        }
    }
}
