using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB
{
    public static class RolSeeder
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "Member" };

            foreach (var roleName in roleNames)
            {
                var rolExist = await roleManager.RoleExistsAsync(roleName);
                if (!rolExist) {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
    }
}
