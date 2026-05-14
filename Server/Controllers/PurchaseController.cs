
using EF_core.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectApi.BLL.interfaces;
using System;
using System.Threading.Tasks;
using System.Security.Claims;
using projectApi.DAL.interfaces;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseBLL _bll;

    public PurchaseController(IPurchaseBLL bll)
    {
        _bll = bll;
    }

    [HttpPost]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> Add([FromBody] PurchaseDTO dto)
    {
        try
        {
            dto.UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var id = await _bll.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id }, dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while adding the purchase.", details = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> Update(int id, [FromBody] PurchaseDTO dto)
    {
        try
        {
            dto.UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _bll.Update(id, dto);
            return Ok(dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the purchase.", details = ex.Message });
        }
    }

    [HttpGet("my/drafts")]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> GetDrafts()
    {
        try
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var drafts = await _bll.GetUserDraftPurchases(userId);
            return Ok(drafts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching drafts.", details = ex.Message });
        }
    }

    [HttpGet("my/confirmed")]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> GetConfirmed()
    {
        try
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var confirmed = await _bll.GetUserConfirmedPurchases(userId);
            return Ok(confirmed);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching confirmed purchases.", details = ex.Message });
        }
    }

    [HttpGet("admin/confirmed")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetAllConfirmed()
    {
        try
        {
            var confirmed = await _bll.GetAllConfirmedPurchases();
            return Ok(confirmed);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching all confirmed purchases.", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var purchaseDto = await _bll.GetById(id);
            if (purchaseDto == null)
                return NotFound(new { message = "Purchase not found" });

            return Ok(purchaseDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching the purchase by ID.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _bll.Delete(id, userId);
            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to delete purchase", detail = ex.Message });
        }
    }

    [HttpPost("{id}/confirm")]
    [Authorize(Roles = "user")]
    public async Task<IActionResult> Confirm(int id)
    {
        try
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _bll.ConfirmPurchase(id, userId);
            return Ok(new { message = "Purchase confirmed successfully." });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while confirming the purchase.",
                details = ex.Message
            });
        }
    }

    [HttpGet("admin/revenue-report")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetRevenueReport()
    {
        try
        {
            var totalRevenue = await _bll.CalculateTotalRevenue();
            return Ok(new { TotalRevenue = totalRevenue });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "An error occurred", Details = ex.Message });
        }
    }

    [HttpGet("grouped-by-gift")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetAllConfirmedGroupedByGift()
    {
        try
        {
            var result = await _bll.GetAllConfirmedPurchasesGroupedByGift();
            return Ok(result);
        }
        catch (Exception ex)
        {
           
            return StatusCode(500, new { Message = "An error occurred", Details = ex.Message });
        }
    }

    [HttpGet("most-expensive-gifts")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetMostExpensiveGiftsWithPurchases()
    {
        try
        {
            var result = await _bll.GetMostExpensiveGiftsWithPurchases();
            return Ok(result);
        }
        catch (Exception ex)
        {
            
            return StatusCode(500, new { Message = "An error occurred", Details = ex.Message });
        }
    }

    [HttpGet("most-purchased")]
    [Authorize(Roles = "manager")]
    public async Task<IActionResult> GetMostPurchasedGifts()
    {
        try
        {
            var result = await _bll.GetMostPurchasedGiftsGroupedByQuantity();
            if (!result.Any())
            {
                
                return NotFound("No purchases found for the most purchased gifts.");
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
           
            return StatusCode(500, new { Message = "An error occurred", Details = ex.Message });
        }
    }

}

