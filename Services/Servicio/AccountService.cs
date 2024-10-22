using DB;
using DB.Helpers;
using DB.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Servicio
{

    public class AccountService : IAccount
    {
        private readonly BdContext _bdContext;
        public AccountService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }

        public async Task<(bool result, string message)> AddProfileMember(ProfileViewModel profileView, string idUser)
        {
            try
            {
                var profileNew = new UserProfile()
                {
                    Address = profileView.Address,
                    Description = profileView.Description,
                    CategoryId = profileView.CategoryId,
                    PhoneNumber = profileView.PhoneNumber,
                    ShowAddressPublicly = profileView.ShowAddressPublicly,
                    ShowPhoneNumberPublicly = profileView.ShowPhoneNumberPublicly,
                    UserId = idUser
                };
                await _bdContext.UserProfiles.AddAsync(profileNew);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<DetailsProfileUserViewModel?> GetProfileByUserId(string userId)
        {
            try
            {
                var getProfileAccount = await _bdContext.UserProfiles.Where(p => p.UserId == userId)
                    .Select(p => new DetailsProfileUserViewModel
                    {
                        Id = p.Id,
                        Address = p.Address,
                        CategoryId = p.CategoryId,
                        PhoneNumber = p.PhoneNumber,
                        ShowAddressPublicly = p.ShowAddressPublicly,
                        ShowPhoneNumberPublicly = p.ShowPhoneNumberPublicly,
                        Description = p.Description,
                        ImageUrl = p.ProfileImageUrl
                    }).FirstOrDefaultAsync();
                return getProfileAccount;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> ProfileExists(string idUser)
        {
            try
            {
                return await _bdContext.UserProfiles.AnyAsync(u => u.UserId == idUser);
            }
            catch (Exception ex) {
                return false;
            }
        }

        public async Task<(bool result, string message)> UpdateImage(byte[]? imgByte, string idUser)
        {
            try
            {
                var profileFind = await _bdContext.UserProfiles.Where(u => u.UserId == idUser).FirstOrDefaultAsync();
                if (profileFind == null)
                {
                    return (false, ConstMessage.NotFound);
                }
                profileFind.ProfileImageUrl = imgByte;
                _bdContext.UserProfiles.Update(profileFind);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<(bool result, string message)> UpdateProfileMember(DetailsProfileUserViewModel detailsProfileUser)
        {
            try
            {
                var userUpdate = await _bdContext.UserProfiles.Where(u => u.Id == detailsProfileUser.Id).FirstOrDefaultAsync();
                if (userUpdate == null)
                {
                    return (false, ConstMessage.NotFound);
                }
                userUpdate.Address = detailsProfileUser.Address;
                userUpdate.PhoneNumber = detailsProfileUser.PhoneNumber;
                userUpdate.Description = detailsProfileUser.Description;
                userUpdate.PhoneNumber = detailsProfileUser.PhoneNumber;
                userUpdate.ShowPhoneNumberPublicly = detailsProfileUser.ShowPhoneNumberPublicly;
                userUpdate.ShowAddressPublicly = detailsProfileUser.ShowAddressPublicly;
                userUpdate.CategoryId = detailsProfileUser.CategoryId;

                _bdContext.UserProfiles.Update(userUpdate);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.NoUpdated);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }
    }
}
