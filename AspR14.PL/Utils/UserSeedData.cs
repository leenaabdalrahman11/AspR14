using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace AspR14.PL.Utils
{

    public class UserSeedData : ISeedData
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserSeedData(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task DataSeed()
        {
            await CreateUserAsync("superAdmin@kashop.coom", "superadmin", "super admin", "Super@1122", "SuperAdmin");

            await CreateUserAsync("admin@kashop.coom", "admin", "admin", "Admin@1122", "Admin");

            await CreateUserAsync("user@kashop.coom", "user", "user", "User@1122", "User");
        }

        private async Task CreateUserAsync(
            string email,
            string userName,
            string fullName,
            string password,
            string role)
        {
            if (await _userManager.FindByEmailAsync(email) != null ||
                await _userManager.FindByNameAsync(userName) != null)
                return;

            var user = new ApplicationUser
            {
                Email = email,
                UserName = userName,
                FullName = fullName,
                PhoneNumber = "0592100103",
                City = "test",
                EmailConfirmed = true,
            };

            var result = await _userManager.CreateAsync(user, password);

            await _userManager.AddToRoleAsync(user, role);
        }
    }
}
