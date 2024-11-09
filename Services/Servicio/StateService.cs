using DB;
using DB.Helpers;
using DB.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.ViewModels;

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
                    Abbreviation = stateView.Abbreviation,
                    Municipalities = stateView.Municipalities.Select(m => new Municipalitie
                    {
                        Name = m.Name,
                        IsActive = true,
                        Slug = m.Slug
                    }).ToList()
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

                var existStateInMuni = await _bdContext.Municipalitie.Where(c => c.StateId == stateDelete.Id).FirstOrDefaultAsync();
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
                return await _bdContext.State
           .Where(c => c.Id == id)
           .Select(s => new StateViewModel
           {
               Id = s.Id,
               Name = s.Name,
               IsActive = s.IsActive,
               Abbreviation = s.Abbreviation,
               Municipalities = s.Municipalities.Select(m => new MunicipalitieViewModel
               {
                   Id = m.Id,
                   IsActive = m.IsActive,
                   Name = m.Name,
                   Slug = m.Slug
               }).ToList()
           })
           .FirstOrDefaultAsync();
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

                var muniListNotId = stateView.Municipalities.Where(m => m.Id == 0).Select(m => new Municipalitie
                {
                    Name = m.Name,
                    IsActive= m.IsActive,
                    StateId = stateView.Id,
                    Slug = m.Slug
                }).ToList();

                var muniListUpdate = stateView.Municipalities.Where(m => m.Id != 0).Select(m => new Municipalitie
                {
                    Id = m.Id,
                    StateId= stateView.Id,
                    Name = m.Name,
                    IsActive = m.IsActive,
                    Slug = m.Slug
                }).ToList();

                _bdContext.State.Update(stateyUpdate);
                _bdContext.Municipalitie.UpdateRange(muniListUpdate);
                await _bdContext.Municipalitie.AddRangeAsync(muniListNotId);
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
