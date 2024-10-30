using DB.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Formatters;
using Services.Interface;
using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Servicio
{
    public class UserService : IUser
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<UserVIewModel?> GetDetailUser(string idUser)
        {
            try
            {
                var result = await _userManager.FindByIdAsync(idUser);
                if (result == null)
                {
                    return null;
                }

                return new UserVIewModel
                {
                    Id = result.Id,
                    Email = result.Email,
                    FullName = result.FullName,
                    UserName = result.UserName
                };
            }
            catch (Exception ex) {
                return null;
            }
        }

        public async Task<List<UserVIewModel>> GetUsersMember()
        {
            try
            {
                var usersMember = await _userManager.GetUsersInRoleAsync("Member");

                return usersMember.Select(u => new UserVIewModel
                {
                    Id = u.Id,
                    Email = u.Email,
                    FullName = u.FullName,
                    UserName = u.UserName
                }).ToList();
            }
            catch (Exception ex) { 
                return new List<UserVIewModel>();
            }
        }
    }
}
