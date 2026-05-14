
using Microsoft.EntityFrameworkCore;
using projectApi.Models;

namespace projectApi.DAL.interfaces
{
    public interface IDonorDal
    {
        Task Add(Donor donor);
        Task Update(Donor donor);
        Task<Donor?> Get(int id);
        Task<List<Donor>> GetAll();
        Task Remove(int id);
        Task<Donor?> GetByEmail(string email);

      




        // פונקציות סינון
        Task<List<Donor>> FilterByName(string name);
        Task<List<Donor>> FilterByEmail(string email);
        Task<List<Donor>> FilterByGiftName(string giftName);
    }
}
