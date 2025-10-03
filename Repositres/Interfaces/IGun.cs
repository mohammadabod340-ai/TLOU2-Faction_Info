using GunsStore.Models;

namespace GunsStore.Repositres.Interfaces
{
    public interface IGun
    {
        Task<Gun> CreateGun(Gun gun);
        Task<Gun> UpdateGun(Gun gun,int id);
        Task DeleteGun(int id);
        Task<Gun> GetGunById(int id);
        Task<List<Gun>> GetGuns();
    }
}
