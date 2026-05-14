
using AutoMapper;
using Microsoft.Extensions.Logging;
using projectApi.BLL.interfaces;
using projectApi.DAL.interfaces;
using EF_core.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using projectApi.Models;

namespace projectApi.BLL
{
    public class DonorBLL : IDonorBLL
    {
        private readonly IDonorDal _donorDal;
        private readonly IMapper _mapper;
        private readonly ILogger<DonorBLL> _logger;

        // Constructor: נוסיף את ה-logger
        public DonorBLL(IDonorDal donorDal, IMapper mapper, ILogger<DonorBLL> logger)
        {
            _donorDal = donorDal;
            _mapper = mapper;
            _logger = logger;
        }

      
        public async Task<int> Add(DonorDTO donorDTO)
        {
            try
            {
                var existingDonor = await _donorDal.GetByEmail(donorDTO.Email);
                if (existingDonor != null)
                {
                    _logger.LogWarning($"Conflict: Email {donorDTO.Email} already exists.");
                    throw new InvalidOperationException("המייל כבר קיים בתורמים");
                }

                var donor = _mapper.Map<Donor>(donorDTO);
                await _donorDal.Add(donor);
                _logger.LogInformation($"Donor with ID {donor.Id} added successfully.");
                return donor.Id;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding donor: {ex.Message}");
                throw;
            }
        }

        public async Task Update(int id, DonorDTO donorDTO)
        {
            try
            {
                var existing = await _donorDal.Get(id);
                if (existing == null)
                {
                    _logger.LogWarning($"Donor with ID {id} not found for update.");
                    throw new KeyNotFoundException("Donor not found");
                }

                var donorWithSameEmail = await _donorDal.GetByEmail(donorDTO.Email);
                if (donorWithSameEmail != null && donorWithSameEmail.Id != id)
                {
                    _logger.LogWarning($"Conflict updating donor ID {id}: Email {donorDTO.Email} already exists.");
                    throw new InvalidOperationException("המייל כבר קיים בתורם אחר");
                }

                var donor = _mapper.Map<Donor>(donorDTO);
                donor.Id = id;
                await _donorDal.Update(donor);
                _logger.LogInformation($"Donor with ID {id} updated successfully.");
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating donor with ID {id}: {ex.Message}");
                throw;
            }
        }
     

        public async Task<DonorDTO?> Get(int id)
        {
            try
            {
                var donor = await _donorDal.Get(id);
                if (donor == null)
                {
                    _logger.LogWarning($"Donor with ID {id} not found.");
                    return null;
                }
                _logger.LogInformation($"Donor with ID {id} retrieved successfully.");
                return _mapper.Map<DonorDTO>(donor);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving donor with ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<List<DonorDTO>> GetAll()
        {
            try
            {
                var donors = await _donorDal.GetAll();
                _logger.LogInformation($"Retrieved all donors.");
                return _mapper.Map<List<DonorDTO>>(donors);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving all donors: {ex.Message}");
                throw;
            }
        }

        public async Task Remove(int id)
        {
            try
            {
                var existing = await _donorDal.Get(id);
                if (existing == null)
                    throw new Exception("Donor not found");

                await _donorDal.Remove(id);
                _logger.LogInformation($"Donor with ID {id} removed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing donor with ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<List<DonorDTO>> FilterByName(string name)
        {
            try
            {
                var donors = await _donorDal.FilterByName(name);
                _logger.LogInformation($"Filtered donors by name: {name}");
                return _mapper.Map<List<DonorDTO>>(donors);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering donors by name {name}: {ex.Message}");
                throw;
            }
        }

        public async Task<List<DonorDTO>> FilterByEmail(string email)
        {
            try
            {
                var donors = await _donorDal.FilterByEmail(email);
                _logger.LogInformation($"Filtered donors by email: {email}");
                return _mapper.Map<List<DonorDTO>>(donors);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering donors by email {email}: {ex.Message}");
                throw;
            }
        }

        public async Task<List<DonorDTO>> FilterByGiftName(string giftName)
        {
            try
            {
                var donors = await _donorDal.FilterByGiftName(giftName);
                _logger.LogInformation($"Filtered donors by gift name: {giftName}");
                return _mapper.Map<List<DonorDTO>>(donors);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering donors by gift name {giftName}: {ex.Message}");
                throw;
            }
        }


    }
}
