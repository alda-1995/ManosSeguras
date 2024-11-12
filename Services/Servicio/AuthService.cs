
using DB.Helpers;
using DB.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Services.Interface;
using Services.ViewModels;
using System;
using System.Security.Claims;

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
                var username = UsernameGeneratorHelper.GenerateUniqueUsername(userAuthViewModel.Email);
                var user = new ApplicationUser { UserName = username, Email = userAuthViewModel.Email, FullName = userAuthViewModel.UserName };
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

        public async Task<(bool result, string message)> UpdateUserInfo(string fullname, string? phoneNumber, string username)
        {
            try
            {
                var userFind = await _userManager.FindByNameAsync(username);
                userFind.FullName = fullname;
                userFind.PhoneNumber = phoneNumber;

                var result = await _userManager.UpdateAsync(userFind);
                if (!result.Succeeded)
                {
                    return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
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
                var userFound = await _userManager.FindByEmailAsync(userAuthViewModel.Email);
                if (userFound == null) { 
                    return (false, "Usuario o contraseña incorrectos.");
                }

                var result = await _signInManager.PasswordSignInAsync(userFound.UserName, userAuthViewModel.Password, userAuthViewModel.RememberMe, lockoutOnFailure: false);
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
                if (user == null)
                {
                    return null;
                }
                return new UserProfileViewModel()
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName,
                    Email = user.Email
                };
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<(bool result, string message, string token)> GenerateResetPasswordToken(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return (false, "No se encontro el usuario.", "");
                }
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                return (true, "", token);
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error, "");
            }
        }

        public async Task<(bool result, string message)> ResetPassword(ResetPasswordViewModel resetPassword)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(resetPassword.Email);
                if (user == null)
                {
                    return (false, "No se encontro el usuario.");
                }
                var result = await _userManager.ResetPasswordAsync(user, resetPassword.Token, resetPassword.Password);
                if (!result.Succeeded)
                {
                    return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<(bool result, string message)> PasswordChange(PasswordChangeViewModel passwordChange, string idUser)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(idUser);
                if (user == null)
                {
                    return (false, "No se encontro el usuario.");
                }
                var result = await _userManager.ChangePasswordAsync(user, passwordChange.CurrentPassword, passwordChange.Password);
                if (!result.Succeeded)
                {
                    return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<(bool result, string message)> SignInOrRegisterExternalSocial(ExternalLoginInfo info, string email, bool isPersistent, bool isPassTwoFactor)
        {
            try
            {
                var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent, isPassTwoFactor);
                if (result.IsLockedOut)
                {
                    return (false, "Tu Cuenta ha sido bloqueda.");
                }
                if (result.RequiresTwoFactor)
                {
                    return (false, "Tu Cuenta ha sido bloqueda.");
                }
                if (!result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(email);
                    var fulllNameFromProvider = info.Principal.FindFirstValue(ClaimTypes.Name);
                    var username = UsernameGeneratorHelper.GenerateUniqueUsername(email);
                    if (user == null) {
                        user = new ApplicationUser
                        {
                            UserName = username,
                            Email = email,
                            FullName = fulllNameFromProvider
                        };
                        var createResult = await _userManager.CreateAsync(user);
                        if (!createResult.Succeeded)
                        {
                            return (false, "Fallo al registrar tu cuenta.");
                        }
                        await _userManager.AddToRoleAsync(user, ConstRols.Member);
                    }
                    else
                    {
                        var addLoginResult = await _userManager.AddLoginAsync(user, info);
                        if (!addLoginResult.Succeeded)
                        {
                            return (false, ConstMessage.Error);
                        }
                    }
                    await _signInManager.SignInAsync(user, isPersistent: false);
                }
                return (true, "");
            }
            catch (Exception)
            {
                return (false, ConstMessage.Error);
            }
        }

        public async Task<ExternalLoginInfo?> GetExternalInfoSocial()
        {
            try
            {
                var info = await _signInManager.GetExternalLoginInfoAsync();
                return info;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public AuthenticationProperties ConfigExternalAuth(string provider, string? urlRedirection)
        {
            return _signInManager.ConfigureExternalAuthenticationProperties(provider, urlRedirection);
        }
    }
}