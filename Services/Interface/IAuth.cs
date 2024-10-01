using DB.Models;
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
        Task<UserProfileViewModel?> GetUserById(string idUser);
        Task<(bool result, string message, string token)> GenerateResetPasswordToken(string email);
        Task<(bool result, string message)> ResetPassword(ResetPasswordViewModel resetPassword);
        Task<(bool result, string message)> PasswordChange(PasswordChangeViewModel passwordChange, string idUser);
        Task<(bool result, string message)> Logout();
    }
}