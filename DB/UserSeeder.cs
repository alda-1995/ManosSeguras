using DB.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB
{
    public static class UserSeeder
    {
        public static async Task SeedUser(UserManager<ApplicationUser> userManager)
        {
            var defaultUser = new ApplicationUser
            {
                UserName = "aldairreyess04@gmail.com",
                Email = "aldairreyess04@gmail.com",
                FullName = "Administrador"
            };
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user == null)
            {
                var result = await userManager.CreateAsync(defaultUser, "oneapp24");
                if (result.Succeeded) {
                    await userManager.AddToRoleAsync(defaultUser, "Admin");
                }
                else
                {
                    // Maneja los errores de creación si es necesario
                    throw new Exception("No se pudo crear el usuario por defecto.");
                }
            }
        }
    }
}
