using EF_core.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectApi.BLL;
using projectApi.BLL.interfaces;
using projectApi.DAL.interfaces;
using projectApi.Models;
using Server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static projectApi.BLL.GiftBLL;

namespace EF_core.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiftController : ControllerBase
    {
        private readonly IGiftBLL _giftBLL;
        private readonly ILogger<GiftController> _logger;

        public GiftController(IGiftBLL giftBLL, ILogger<GiftController> logger)
        {
            _giftBLL = giftBLL;
            _logger = logger;
        }
        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            var categories = Enum.GetNames(typeof(Category));
            return Ok(categories);
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var gifts = await _giftBLL.GetAll();
                return Ok(gifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בהבאת המתנות", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var gift = await _giftBLL.Get(id);
                if (gift == null) return NotFound(new { message = "המתנה לא נמצאה" });
                return Ok(gift);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בהבאת המתנה", details = ex.Message });
            }
        }
        [HttpGet("GiftOrWinner/{id}")]
        public async Task<IActionResult> GetGiftOrWinnerReport(int id)
        {
            try
            {
                var gift = await _giftBLL.GetGiftOrWinnerReport(id);
                if (gift == null) return NotFound(new { message = "המתנה לא נמצאה" });
                return Ok(gift);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בהבאת המתנה", details = ex.Message });
            }
        }


       
        [HttpPost]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Post([FromBody] GiftDTO giftDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to add new gift with details: {GiftDetails}", giftDTO);

                var gift = await _giftBLL.Add(giftDTO);

                _logger.LogInformation("Gift added successfully with ID: {GiftId}", gift.Id);

                return CreatedAtAction(nameof(Get), new { id = gift.Id }, gift);
            }
            catch (CustomException ex)
            {
                _logger.LogWarning("Custom exception occurred while adding gift: {ErrorMessage}", ex.Message);
                return Conflict(new { message = ex.Message }); // 409
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error adding gift");
                return StatusCode(500, "Internal server error");
            }
        }

        

        [HttpPut("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Put(int id, [FromBody] GiftDTO giftDTO)
        {
            try
            {
                var updatedGift = await _giftBLL.Update(id, giftDTO);
                return Ok(updatedGift);
            }
            catch (CustomException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating gift");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _giftBLL.Remove(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה במחיקת המתנה", details = ex.Message });
            }
        }

        [HttpGet("filter/category")]
        public async Task<IActionResult> FilterByCategory([FromQuery] Category category)
        {
            try
            {
                var gifts = await _giftBLL.FilterByCategory(category);
                return Ok(gifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בסינון לפי קטגוריה", details = ex.Message });
            }
        }
       


        [HttpGet("filter/name")]
        public async Task<IActionResult> FilterByGiftName([FromQuery] string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name))
                    return BadRequest("יש לספק שם מתנה לסינון");

                var gifts = await _giftBLL.FilterByName(name);
                return Ok(gifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בסינון לפי שם מתנה", details = ex.Message });
            }
        }

        [HttpGet("filter/donor")]
        public async Task<IActionResult> FilterByDonorName([FromQuery] string donorName)
        {
            try
            {
                if (string.IsNullOrEmpty(donorName))
                    return BadRequest("יש לספק שם תורם לסינון");

                var gifts = await _giftBLL.FilterByDonorName(donorName);
                return Ok(gifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "שגיאה בסינון לפי שם תורם", details = ex.Message });
            }
        }

        [HttpGet("filter/purchasers")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> FilterByPurchasersCount([FromQuery] int min)
        {
            try
            {
                if (min < 0)
                    return BadRequest("מספר רוכשים חייב להיות חיובי");

                var gifts = await _giftBLL.FilterByPurchasersCount(min);
                return Ok(gifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "שגיאה בסינון לפי מספר רוכשים",
                    details = ex.Message
                });
            }
        }
        

        // פונקציה להגרלת זוכה למתנה ספציפית
      
        [HttpPost("draw/{giftId}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<GiftWinnerReport>> DrawWinnerForGift(int giftId)
        {
            try
            {
                _logger.LogInformation($"Starting the raffle for gift ID: {giftId}");
                var winner = await _giftBLL.DrawWinnerForGift(giftId);// מבצע את ההגרלה ומחזיר את פרטי הזוכה
                _logger.LogInformation($"Raffle completed successfully for gift ID: {giftId}. Winner: {winner.WinnerName}");
                return Ok(winner); // מחזיר את פרטי הזוכה
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred during the raffle for gift ID: {giftId}. Error: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

       
        [HttpGet("gift-winners-report")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> GetGiftWinnersReport()
        {
            try
            {
                // הוספת לוג להודעה כשפונקציה מתחילה לפעול
                _logger.LogInformation("Getting gift winners report.");

                var winnerReports = await _giftBLL.GetGiftWinnerReport();

                // לוג נוסף אחרי שהמידע הוחזר
                _logger.LogInformation("Successfully retrieved gift winners report.");

                return Ok(winnerReports);
            }
            catch (Exception ex)
            {
                // לוג שגיאה במקרה של בעיה
                _logger.LogError($"An error occurred while retrieving gift winners report: {ex.Message}", ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        
            // Endpoint לשלוף את המתנות של תורם לפי ה-ID שלו
            [HttpGet("donor/{donorId}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<List<GiftDTO>>> GetGiftsByDonorId(int donorId)
            {
                try
                {
                
                    var gifts = await _giftBLL.GetGiftsByDonorIdAsync(donorId);
                    return Ok(gifts);  // מחזירים את המתנות
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "No gifts found for the donor.");
                    return NotFound(ex.Message);  // אם לא נמצאו מתנות, מחזירים תשובה של לא נמצא
                }
               
            }
        

    }
}