using DB.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IAuth
    {
        Task<(bool result, string message)> RegisterUser(RegisterAuthViewModel userAuthViewModel);
        Task<(bool result, string message)> SignIn(UserAuthViewModel userAuthViewModel);
        Task<(bool result, string message)> UpdateUserInfo(string fullname, string? phoneNumber, string username);
        Task<(bool result, string message)> SignInOrRegisterExternalSocial(ExternalLoginInfo info, string email, bool isPersistent, bool isPassTwoFactor);
        Task<ExternalLoginInfo?> GetExternalInfoSocial();
        AuthenticationProperties ConfigExternalAuth(string provider, string? urlRedirection);
        Task<UserProfileViewModel?> GetUserById(string idUser);
        Task<(bool result, string message, string token)> GenerateResetPasswordToken(string email);
        Task<(bool result, string message)> ResetPassword(ResetPasswordViewModel resetPassword);
        Task<(bool result, string message)> PasswordChange(PasswordChangeViewModel passwordChange, string idUser);
        Task<(bool result, string message)> Logout();
    }
}