using GunsStore.Models;
using GunsStore.Repositres.Interfaces;

namespace GunsStore.Repositres.Services
{
    public class GunService : IGun
    {
        public Task<Gun> CreateGun(Gun gun)
        {
            throw new NotImplementedException();
        }

        public Task DeleteGun(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Gun> GetGunById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Gun>> GetGuns()
        {
            throw new NotImplementedException();
        }

        public Task<Gun> UpdateGun(Gun gun, int id)
        {
            throw new NotImplementedException();
        }
    }
}
