using EF_core.DAL;
using Microsoft.EntityFrameworkCore;
using projectApi.DAL.interfaces;
using projectApi.Models;

namespace projectApi.DAL
{
    public class DonorDal : IDonorDal
    {
        private readonly ChineseSaleContext _context;

        public DonorDal(ChineseSaleContext context)
        {
            _context = context;
        }

        public async Task Add(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
            await _context.SaveChangesAsync();
        }
        public async Task<Donor?> GetByEmail(string email)
        {
            return await _context.Donors
                .FirstOrDefaultAsync(d => d.Email == email);
        }


        public async Task Update(Donor donor)
        {
            var existingDonor = await _context.Donors
                .Include(d => d.Gifts)
                .FirstOrDefaultAsync(d => d.Id == donor.Id);

            if (existingDonor == null)
                throw new Exception("Donor not found");

            existingDonor.Name = donor.Name ?? existingDonor.Name;
            existingDonor.Email = donor.Email ?? existingDonor.Email;
            existingDonor.Phone = donor.Phone ?? existingDonor.Phone;

            

            await _context.SaveChangesAsync();
        }

        public async Task<Donor?> Get(int id)
        {
            return await _context.Donors
                .Include(d => d.Gifts)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Donor>> GetAll()
        {
            return await _context.Donors
                .Include(d => d.Gifts)
                .ToListAsync();
        }

        public async Task Remove(int id)
        {
            var donor = await Get(id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
        }

        
            public async Task<List<Donor>> FilterByName(string name)
            {
                if (string.IsNullOrEmpty(name))
                    return new List<Donor>();

                return await _context.Donors
                    .Include(d => d.Gifts)
                    .Where(d => EF.Functions.Like(d.Name, $"%{name}%")) // שימוש ב-LIKE עבור SQL
                    .ToListAsync();
            }

            public async Task<List<Donor>> FilterByEmail(string email)
            {
                if (string.IsNullOrEmpty(email))
                    return new List<Donor>();

                return await _context.Donors
                    .Include(d => d.Gifts)
                    .Where(d => EF.Functions.Like(d.Email, $"%{email}%")) // שימוש ב-LIKE עבור SQL
                    .ToListAsync();
            }

            public async Task<List<Donor>> FilterByGiftName(string giftName)
            {
                if (string.IsNullOrEmpty(giftName))
                    return new List<Donor>();

                return await _context.Donors
                    .Include(d => d.Gifts)
                    .Where(d => d.Gifts.Any(g => EF.Functions.Like(g.Name, $"%{giftName}%"))) // סינון על שם המתנה עם LIKE
                    .ToListAsync();
            }
        }

    }

