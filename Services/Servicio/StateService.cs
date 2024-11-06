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
    public class StateService : IState
    {
        private readonly BdContext _bdContext;

        public StateService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }

        public async Task<(bool result, string message)> AddState(StateViewModel stateView)
        {
            try
            {
                var exist = await _bdContext.State.Where(c => c.Name.ToLower() == stateView.Name.ToLower()).FirstOrDefaultAsync();

                if (exist != null)
                {
                    return (false, ConstMessage.Duplicated);
                }

                var state = new State()
                {
                    Name = stateView.Name,
                    IsActive = stateView.IsActive,
                    Abbreviation = stateView.Abbreviation
                };

                await _bdContext.State.AddAsync(state);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<(bool result, string message)> DeleteState(int id)
        {
            try
            {
                var stateDelete = await _bdContext.State.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (stateDelete == null)
                {
                    return (false, ConstMessage.NotFound);
                }

                var existStateInMuni = await _bdContext.Municipalitie.Where(c => c.IdState == stateDelete.Id).FirstOrDefaultAsync();
                if (existStateInMuni != null)
                {
                    return (false, "El estado ya ha sido asignada.");
                }

                _bdContext.State.Remove(stateDelete);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<StateViewModel?> DetailState(int? id)
        {
            try
            {
                return await _bdContext.State.Where(c => c.Id == id)
                .Select(s => new StateViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    IsActive = s.IsActive,
                    Abbreviation = s.Abbreviation
                }).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<StateViewModel>> GetAllState()
        {
            try
            {
                return await _bdContext.State.Select(s => new StateViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    IsActive = s.IsActive,
                    Abbreviation = s.Abbreviation
                }).ToListAsync();
            }
            catch (Exception ex)
            {
                return new List<StateViewModel>();
            }
        }

        public async Task<List<StateViewModel>> GetStateByActive(bool isActive)
        {
            try
            {
                return await _bdContext.State.Where(s => s.IsActive == isActive).Select(s => new StateViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    IsActive = s.IsActive,
                    Abbreviation = s.Abbreviation
                }).ToListAsync();
            }
            catch (Exception ex)
            {
                return new List<StateViewModel>();
            }
        }

        public async Task<(bool result, string message)> UpdateState(StateViewModel stateView)
        {
            try
            {
                var stateyUpdate = await _bdContext.State.Where(c => c.Id == stateView.Id).FirstOrDefaultAsync();
                if (stateyUpdate == null)
                {
                    return (false, ConstMessage.NotFound);
                }

                stateyUpdate.Name = stateView.Name;
                stateyUpdate.IsActive = stateView.IsActive;
                stateyUpdate.Abbreviation = stateView.Abbreviation;

                _bdContext.State.Update(stateyUpdate);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Updated);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoUpdated);
            }
        }
    }
}
