
using EF_core.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectApi.BLL;
using projectApi.BLL.interfaces;

[ApiController]
[Authorize(Roles = "manager")]
[Route("api/[controller]")]
public class DonorController : ControllerBase
{
    private readonly IDonorBLL _donorBLL;
    private readonly ILogger<DonorBLL> _logger;

    public DonorController(IDonorBLL donorBLL, ILogger<DonorBLL> logger)
    {
        _donorBLL = donorBLL;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var donors = await _donorBLL.GetAll();
            return Ok(donors);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        try
        {
            var donor = await _donorBLL.Get(id);
            if (donor == null)
                return NotFound();

            return Ok(donor);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

 
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] DonorDTO donorDTO)
        {
            if (donorDTO == null || string.IsNullOrEmpty(donorDTO.Name) || string.IsNullOrEmpty(donorDTO.Email))
                return BadRequest("שם או אימייל חסרים");

            try
            {
                var id = await _donorBLL.Add(donorDTO);
                _logger.LogInformation($"Donor with ID {id} added successfully.");
                return CreatedAtAction(nameof(Get), new { id }, donorDTO);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Conflict adding donor with email {donorDTO.Email}: {ex.Message}");
                return Conflict(ex.Message); // 409
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding donor: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] DonorDTO donorDTO)
        {
            if (donorDTO == null || string.IsNullOrEmpty(donorDTO.Name) || string.IsNullOrEmpty(donorDTO.Email))
                return BadRequest("שם או אימייל חסרים");

            try
            {
                var existing = await _donorBLL.Get(id);
                if (existing == null)
                {
                    _logger.LogWarning($"Donor with ID {id} not found for update.");
                    return NotFound();
                }

                await _donorBLL.Update(id, donorDTO);
                _logger.LogInformation($"Donor with ID {id} updated successfully.");
                return Ok(donorDTO);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Conflict updating donor with ID {id} and email {donorDTO.Email}: {ex.Message}");
                return Conflict(ex.Message); // 409
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating donor with ID {id}: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
    

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var existing = await _donorBLL.Get(id);
            if (existing == null)
                return NotFound();

            await _donorBLL.Remove(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("filter/name")]
    public async Task<IActionResult> FilterByName([FromQuery] string name)
    {
        try
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("יש לספק שם לסינון");

            return Ok(await _donorBLL.FilterByName(name));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("filter/email")]
    public async Task<IActionResult> FilterByEmail([FromQuery] string email)
    {
        try
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("יש לספק אימייל לסינון");

            return Ok(await _donorBLL.FilterByEmail(email));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("filter/gift")]
    public async Task<IActionResult> FilterByGiftName([FromQuery] string giftName)
    {
        try
        {
            if (string.IsNullOrEmpty(giftName))
                return BadRequest("יש לספק שם מתנה לסינון");

            return Ok(await _donorBLL.FilterByGiftName(giftName));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    
}

}
