using EF_core.Models.DTO;
using projectApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectApi.DAL.interfaces
{
    public interface IGiftDal
    {
        Task Add(Gift gift);
        Task Update(Gift gift);
        Task<Gift?> Get(int id);
        Task<List<Gift>> GetAll();
        Task Remove(int id);

        Task<List<Gift>> FilterByCategory(Category? category);
        //Task<List<Gift>> GetSortedByPrice();
        Task<List<Gift>> GetSortedByPrice(bool descending);
         //Task<List<Gift>> FilterByGiftName(string name);
        Task<List<Gift>> FilterByDonorName(string donorName);
        Task<List<Gift>> FilterByName(string namePart);
        Task<List<Gift>> FilterByPurchasersCount(int minPurchasers);
        Task<bool> NameExistsExact(string name, int? ignoreId = null);
        //Task<bool> NameExistsExact(string name);
        //Task<List<Gift>> GetSortedGifts(string sortBy);
        Task SaveGiftWinner(Gift gift);
        Task<List<Gift>> GetGiftsByDonorIdAsync(int donorId);
    }
}
