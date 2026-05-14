

using EF_core.Models.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectApi.BLL.interfaces
{
    public interface IDonorBLL
    {

        Task<int> Add(DonorDTO donorDTO); // ← שינוי חתימה בלבד
        Task Update(int id, DonorDTO donorDTO);
        Task<DonorDTO?> Get(int id);
        Task<List<DonorDTO>> GetAll();
        Task Remove(int id);

        Task<List<DonorDTO>> FilterByName(string name);
        Task<List<DonorDTO>> FilterByEmail(string email);
        Task<List<DonorDTO>> FilterByGiftName(string giftName);

    }
}
