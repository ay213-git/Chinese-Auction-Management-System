using EF_core.DAL;
using Microsoft.EntityFrameworkCore;
using projectApi.DAL.interfaces;
using projectApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectApi.DAL
{
    public class GiftDal : IGiftDal
    {
        private readonly ChineseSaleContext _context;

        public GiftDal(ChineseSaleContext context)
        {
            _context = context;
        }

        public async Task Add(Gift gift)
        {
            
           // gift.IsRaffleDone = false;       // תמיד ברירת מחדל FALSE


            await _context.Gifts.AddAsync(gift);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Gift gift)
        {
            var existingGift = await _context.Gifts
                .Include(g => g.Donor)
                .FirstOrDefaultAsync(g => g.Id == gift.Id);

            if (existingGift == null)
                throw new Exception("Gift not found");

            // עדכון שדות
            existingGift.Name = gift.Name ?? existingGift.Name;
            existingGift.Description = gift.Description ?? existingGift.Description;
            existingGift.ImagePath = gift.ImagePath ?? existingGift.ImagePath;
            existingGift.Category = gift.Category ?? existingGift.Category;
            if (gift.Price != 0)
            {
                existingGift.Price = gift.Price;
            }


            if (existingGift.DonorId != gift.DonorId)
            {
                var donor = await _context.Donors.FindAsync(gift.DonorId);
                if (donor == null) throw new Exception("Donor not found");
                existingGift.Donor = donor;
                existingGift.DonorId = gift.DonorId;
            }

            await _context.SaveChangesAsync();
        }


        public async Task<Gift?> Get(int id) =>
            await _context.Gifts.Include(g => g.Donor).FirstOrDefaultAsync(g => g.Id == id);

        public async Task<List<Gift>> GetAll() =>
            await _context.Gifts.Include(g => g.Donor).ToListAsync();

        public async Task Remove(int id)
        {
            var gift = await Get(id);
            if (gift != null)
            {
                _context.Gifts.Remove(gift);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Gift>> FilterByName(string namePart)
        {
            return await _context.Gifts
                .AsNoTracking()
                .Where(g => EF.Functions.Like(g.Name, $"%{namePart}%"))
                .ToListAsync();
        }
   
        public async Task<bool> NameExistsExact(string name, int? ignoreId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // נורמליזציה בסיסית: הסרת רווחים מיותרים בלבד
            var normalizedName = name.Trim();

            // שאילתא שניתנת לתרגום ל-SQL
            var query = _context.Gifts
                .AsNoTracking()
                .Where(g => g.Name.Trim() == normalizedName);

            // אם יש ID שצריך להתעלם ממנו (לעריכה), נשמיט אותו
            if (ignoreId.HasValue)
            {
                query = query.Where(g => g.Id != ignoreId.Value);
            }

            return await query.AnyAsync();
        }


        public async Task<List<Gift>> FilterByCategory(Category? category) =>
            await _context.Gifts.Include(g => g.Donor)
                .Where(g => g.Category != null && g.Category == category)
                .ToListAsync();

        public async Task<List<Gift>> GetSortedByPrice(bool descending = true)
        {
            var query = _context.Gifts
                .AsQueryable();

            // אם המיון הוא בסדר יורד (descending=true)
            if (descending)
            {
                query = query.OrderByDescending(g => g.Price); // מיון יורד לפי מחיר
            }
            else
            {
                query = query.OrderBy(g => g.Price); // מיון עולה לפי מחיר
            }

            return await query.ToListAsync();
        }

        public async Task<List<Gift>> FilterByDonorName(string donorName)
        {
            return await _context.Gifts.Include(g => g.Donor)
                .Where(g => g.Donor != null && EF.Functions.Like(g.Donor.Name, $"%{donorName}%"))
                .ToListAsync();
        }


        public async Task<List<Gift>> GetGiftsByDonorIdAsync(int donorId)
        {
            return await _context.Gifts
                                 .Where(g => g.DonorId == donorId)
                                 .ToListAsync();
        }

        public async Task SaveGiftWinner(Gift gift)
        {
            var existingGift = await _context.Gifts.FindAsync(gift.Id);
            if (existingGift == null)
            {
                throw new Exception("Gift not found");
            }

            existingGift.WinnerUserId = gift.WinnerUserId;
            existingGift.IsRaffleDone = gift.IsRaffleDone;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Gift>> FilterByPurchasersCount(int minPurchasers)
        {
            var gifts = await _context.Gifts
                .AsNoTracking()
                .Include(g => g.Donor)
                .Where(g => _context.Purchases
                    .Where(p => p.GiftId == g.Id && p.IsConfirmed)
                    .Select(p => p.UserId)
                    .Distinct()
                    .Count() >= minPurchasers)
                .ToListAsync();

            return gifts;
        }



    }

}