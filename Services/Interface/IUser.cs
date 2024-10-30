using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IUser
    {
        Task<List<UserVIewModel>> GetUsersMember();

        Task<UserVIewModel?> GetDetailUser(string idUser);
    }
}
