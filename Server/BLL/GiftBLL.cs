using AutoMapper;
using EF_core.Models.DTO;
using Microsoft.Extensions.Logging;
using projectApi.BLL.interfaces;
using projectApi.DAL.interfaces;
using projectApi.Models;
using Server.BLL;
using Server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace projectApi.BLL
{
    public class GiftBLL : IGiftBLL
    {
        private readonly IGiftDal _giftDal;
        private readonly IPurchaseDal _purchaseDal;
        private readonly IUserDal _userDal;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly ILogger<GiftBLL> _logger;

        public GiftBLL(IGiftDal giftDal, IMapper mapper, IPurchaseDal purchaseDal, IUserDal userDal, IEmailService emailService, ILogger<GiftBLL> logger)
        {
            _giftDal = giftDal;
            _purchaseDal = purchaseDal;
            _userDal = userDal;
            _mapper = mapper;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<GiftDTO> Add(GiftDTO giftDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to add gift with name: {GiftName}", giftDTO.Name);

                if (await _giftDal.NameExistsExact(giftDTO.Name))
                {
                    _logger.LogWarning("Gift name {GiftName} already exists", giftDTO.Name);
                    throw new CustomException("The gift name already exists. Please choose a different name.");
                }

                var gift = _mapper.Map<Gift>(giftDTO);
                gift.Id = 0;

                await _giftDal.Add(gift);
                _logger.LogInformation("Gift with ID {GiftId} added successfully.", gift.Id);

                return _mapper.Map<GiftDTO>(gift);
            }
            catch (CustomException ex)
            {
                _logger.LogError(ex, "Error: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding gift: {Message}", ex.Message);
                throw new CustomException("Failed to add gift.", ex);
            }
        }

        public async Task Remove(int id)
        {
            try
            {
                var existingGift = await _giftDal.Get(id);
                if (existingGift == null)
                    throw new CustomException("Gift not found");

                if (existingGift.IsRaffleDone)
                {
                    _logger.LogWarning("Gift with ID {GiftId} has already had a raffle drawn, cannot remove.", id);
                    throw new CustomException("Cannot remove gift because the raffle has already been done.");
                }

                await _giftDal.Remove(id);
                _logger.LogInformation($"Gift with ID {id} removed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing gift with ID {id}: {ex.Message}");
                throw new CustomException("Failed to remove gift.", ex);
            }
        }

        public async Task<GiftDTO> Update(int id, GiftDTO giftDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to update gift ID: {GiftId}", id);

                var existingGift = await _giftDal.Get(id);
                if (existingGift == null)
                {
                    _logger.LogWarning("Gift with ID {GiftId} not found", id);
                    throw new CustomException($"Gift with ID {id} not found");
                }

                if (existingGift.IsRaffleDone)
                {
                    _logger.LogWarning("Gift with ID {GiftId} has already had a raffle drawn, cannot update.", id);
                    throw new CustomException("Cannot update gift because the raffle has already been done.");
                }

                if (await _giftDal.NameExistsExact(giftDTO.Name, id) && existingGift.Name != giftDTO.Name)
                {
                    _logger.LogWarning("Gift name {GiftName} already exists", giftDTO.Name);
                    throw new CustomException("The gift name already exists. Please choose a different name.");
                }

                _mapper.Map(giftDTO, existingGift);
                await _giftDal.Update(existingGift);

                _logger.LogInformation("Gift with ID {GiftId} updated successfully.", id);
                return _mapper.Map<GiftDTO>(existingGift);
            }
            catch (CustomException ex)
            {
                _logger.LogError(ex, "Error: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating gift ID {GiftId}: {Message}", id, ex.Message);
                throw new CustomException("Failed to update gift.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByName(string namePart)
        {
            try
            {
                _logger.LogInformation("Filtering gifts by name part: {NamePart}", namePart);
                var gifts = await _giftDal.FilterByName(namePart);
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering gifts by name: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> NameExistsExact(string name)
        {
            try
            {
                _logger.LogInformation("Checking if exact name exists: {Name}", name);
                return await _giftDal.NameExistsExact(name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if name exists: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<object?> GetGiftOrWinnerReport(int giftId)
        {
            try
            {
                var gift = await _giftDal.Get(giftId);
                if (gift == null)
                {
                    _logger.LogWarning($"Gift with ID {giftId} not found.");
                    throw new CustomException($"Gift with ID {giftId} not found.");
                }

                if (gift.IsRaffleDone && gift.WinnerUserId != null)
                {
                    var winner = await _userDal.GetById(gift.WinnerUserId.Value);
                    if (winner == null)
                    {
                        _logger.LogError($"Winner not found for gift ID {giftId}.");
                        throw new CustomException("Winner user not found.");
                    }
                    _logger.LogInformation("Returning winner report for gift {GiftId}.", giftId);
                    return new GiftWinnerReport
                    {
                        GiftName = gift.Name,
                        WinnerName = winner.UserName,
                        WinnerEmail = winner.Email
                    };
                }
                _logger.LogInformation("Returning gift details for gift {GiftId}.", giftId);

                return _mapper.Map<GiftDTO>(gift);
            }
            catch (CustomException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving gift or winner report for gift ID {giftId}: {ex.Message}");
                throw new CustomException("Failed to retrieve gift or winner report.", ex);
            }
        }

        public async Task<GiftDTO?> Get(int id)
        {
            try
            {
                var gift = await _giftDal.Get(id);
                if (gift == null)
                {
                    _logger.LogWarning($"Gift with ID {id} not found.");
                    return null;
                }
                _logger.LogInformation($"Gift with ID {id} retrieved successfully.");
                return _mapper.Map<GiftDTO>(gift);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving gift with ID {id}: {ex.Message}");
                throw new CustomException("Failed to retrieve gift.", ex);
            }
        }

        public async Task<List<GiftDTO>> GetAll()
        {
            try
            {
                var gifts = await _giftDal.GetAll();
                _logger.LogInformation($"Retrieved all gifts.");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving all gifts: {ex.Message}");
                throw new CustomException("Failed to retrieve all gifts.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByCategory(Category category)
        {
            try
            {
                var gifts = await _giftDal.FilterByCategory(category);
                _logger.LogInformation($"Filtered gifts by category: {category}");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering gifts by category {category}: {ex.Message}");
                throw new CustomException("Failed to filter gifts by category.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByPrice(bool descending)
        {
            try
            {
                var gifts = await _giftDal.GetSortedByPrice(descending);
                _logger.LogInformation($"Filtered gifts by price, descending: {descending}");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering gifts by price: {ex.Message}");
                throw new CustomException("Failed to filter gifts by price.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByGiftName(string name)
        {
            try
            {
                var gifts = await _giftDal.FilterByName(name);
                _logger.LogInformation($"Filtered gifts by name: {name}");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering gifts by name {name}: {ex.Message}");
                throw new CustomException("Failed to filter gifts by name.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByDonorName(string donorName)
        {
            try
            {
                var gifts = await _giftDal.FilterByDonorName(donorName);
                _logger.LogInformation($"Filtered gifts by donor name: {donorName}");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering gifts by donor name {donorName}: {ex.Message}");
                throw new CustomException("Failed to filter gifts by donor name.", ex);
            }
        }

        public async Task<List<GiftDTO>> FilterByPurchasersCount(int minPurchasers)
        {
            try
            {
                var gifts = await _giftDal.FilterByPurchasersCount(minPurchasers);
                _logger.LogInformation($"Filtered gifts by minimum purchasers count: {minPurchasers}");
                return _mapper.Map<List<GiftDTO>>(gifts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering gifts by purchasers count {minPurchasers}: {ex.Message}");
                throw new CustomException("Failed to filter gifts by purchasers count.", ex);
            }
        }

        public async Task<List<GiftWinnerReport>> GetGiftWinnerReport()
        {
            try
            {
                var giftsWithWinners = await _giftDal.GetAll();
                var report = new List<GiftWinnerReport>();

                foreach (var gift in giftsWithWinners)
                {
                    if (gift.IsRaffleDone && gift.WinnerUserId.HasValue)
                    {
                        var winnerUser = await _userDal.GetById(gift.WinnerUserId.Value);

                        if (winnerUser != null)
                        {
                            var winnerReport = new GiftWinnerReport
                            {
                                GiftName = gift.Name,
                                WinnerName = winnerUser.UserName,
                                WinnerEmail = winnerUser.Email
                            };

                            report.Add(winnerReport);
                        }
                        else
                        {
                            _logger.LogWarning($"Winner with ID {gift.WinnerUserId} not found for gift {gift.Name}");
                        }
                    }
                }

                _logger.LogInformation($"Generated gift winner report with {report.Count} entries.");
                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating gift winner report: {ex.Message}");
                throw new CustomException("Failed to generate gift winner report.", ex);
            }
        }

        public async Task<List<GiftDTO>> GetGiftsByDonorIdAsync(int donorId)
        {
            var gifts = await _giftDal.GetGiftsByDonorIdAsync(donorId);

            if (gifts == null || gifts.Count == 0)
            {
                throw new CustomException("No gifts found for this donor.");
            }

            return _mapper.Map<List<GiftDTO>>(gifts);
        }

        private static readonly Random _random = new Random();

        public async Task<GiftWinnerReport> DrawWinnerForGift(int giftId)
        {
            try
            {
                var gift = await _giftDal.Get(giftId);
                if (gift == null)
                    throw new CustomException("Gift not found");

                if (gift.IsRaffleDone)
                    throw new CustomException("Raffle already done for this gift");

                var confirmedPurchases = await _purchaseDal.GetConfirmedPurchasesByGiftId(giftId);
                if (confirmedPurchases == null || !confirmedPurchases.Any())
                    throw new CustomException("No confirmed purchases for this gift");

                int totalTickets = confirmedPurchases.Sum(p => p.Quantity);
                if (totalTickets == 0)
                    throw new CustomException("No valid tickets for raffle");

                int winnerTicket = _random.Next(totalTickets);

                int cumulative = 0;
                Purchase? winnerPurchase = null;
                foreach (var purchase in confirmedPurchases)
                {
                    cumulative += purchase.Quantity;
                    if (winnerTicket < cumulative)
                    {
                        winnerPurchase = purchase;
                        break;
                    }
                }

                if (winnerPurchase == null)
                    throw new CustomException("Failed to determine winner");

                gift.WinnerUserId = winnerPurchase.UserId;
                gift.IsRaffleDone = true;
                await _giftDal.SaveGiftWinner(gift);

                var winnerUser = winnerPurchase.User;
                if (winnerUser == null)
                    throw new CustomException("Winner user not found");

                var report = new GiftWinnerReport
                {
                    GiftName = gift.Name,
                    WinnerName = winnerUser.UserName,
                    WinnerEmail = winnerUser.Email
                };

                try
                {
                    await _emailService.SendEmailAsync(
                        report.WinnerEmail,
                        "Congratulations!",
                        $"Hello {report.WinnerName}, you won the gift: {gift.Name}"
                    );
                }
                catch (Exception mailEx)
                {
                    _logger.LogError($"Failed to send email for gift {giftId} to {report.WinnerEmail}: {mailEx.Message}");
                }

                _logger.LogInformation($"Winner for gift ID {giftId}: {report.WinnerName}");
                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error drawing winner for gift ID {giftId}: {ex.Message}");
                throw new CustomException("Failed to draw winner.", ex);
            }
        }

        public class CustomException : Exception
        {
            public CustomException() { }

            public CustomException(string message)
                : base(message) { }

            public CustomException(string message, Exception inner)
                : base(message, inner) { }
        }
    }
}
