using DB;
using DB.Helpers;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Servicio
{
    public class MunicipalitieService : IMunicipalitie
    {
        private readonly BdContext _bdContext;

        public MunicipalitieService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }

        public async Task<(bool result, string message)> DeleteMunicipalitie(int id)
        {
            try
            {
                var muniDelete = await _bdContext.Municipalitie.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (muniDelete == null)
                {
                    return (false, ConstMessage.NotFound);
                }

                _bdContext.Municipalitie.Remove(muniDelete);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }
    }
}
