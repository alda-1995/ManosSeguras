using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IState
    {
        Task<List<StateViewModel>> GetAllState();
        Task<List<StateViewModel>> GetStateByActive(bool isActive);
        Task<(bool result, string message)> AddState(StateViewModel stateView);
        Task<StateViewModel?> DetailState(int? id);
        Task<(bool result, string message)> UpdateState(StateViewModel stateView);
        Task<(bool result, string message)> DeleteState(int id);
    }
}
