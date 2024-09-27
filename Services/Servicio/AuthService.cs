
using DB.Helpers;
using DB.Models;
using Microsoft.AspNetCore.Identity;
using Services.Interface;
using Services.ViewModels;

namespace Services.Servicio
{
    public class AuthService : IAuth
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<(bool result, string message)> RegisterUser(RegisterAuthViewModel userAuthViewModel)
        {
            try
            {
                var user = new ApplicationUser { UserName = userAuthViewModel.Email, Email = userAuthViewModel.Email, FullName = userAuthViewModel.UserName };
                var result = await _userManager.CreateAsync(user, userAuthViewModel.Password);
                if (!result.Succeeded)
                {
                    return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                await _userManager.AddToRoleAsync(user, ConstRols.Member);
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<(bool result, string message)> SignIn(UserAuthViewModel userAuthViewModel)
        {
            try
            {
                var result = await _signInManager.PasswordSignInAsync(userAuthViewModel.Email, userAuthViewModel.Password, userAuthViewModel.RememberMe, lockoutOnFailure: false);
                if (!result.Succeeded)
                {
                    return (false, "Usuario o contraseña incorrectos.");
                }
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<(bool result, string message)> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<UserProfileViewModel?> GetUserById(string idUser)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(idUser);
                if(user == null)
                {
                    return null;
                }
                return new UserProfileViewModel()
                {
                    Id = user.Id,
                    FullName = user.FullName
                };
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
