
using EF_core.Models;
using EF_core.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserBLL _userBLL;

    public UserController(IUserBLL userBLL)
    {
        _userBLL = userBLL;
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] UserDTO userDto)
    {
        try
        {
            await _userBLL.Create(userDto);  // יצירת המשתמש
                                             // מחזירים אובייקט JSON עם הודעת הצלחה
            return Ok(new { success = true, message = "User created successfully" });
        }
        catch (InvalidOperationException ex)
        {
            // אם יש שגיאה כמו "מייל כבר קיים", מחזירים BadRequest עם הודעת שגיאה
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            // כל שגיאה אחרת מחזירים עם קוד 500
            return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
        }
    }

    // קבלת כל המשתמשים (רק למנהל)
    [HttpGet("all")]
    [Authorize(Roles = "manager")]
    public async Task<ActionResult> GetAllUsers()
    {
        try
        {
            var users = await _userBLL.GetAll();
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // עדכון משתמש
    [HttpPut("update/{id}")]
    [Authorize(Roles = "manager")]
    public async Task<ActionResult> UpdateUser(int id, [FromBody] UserDTO userDto)
    {
        try
        {
            var existingUser = await _userBLL.GetById(id);
            if (existingUser == null)
                return NotFound("User not found");

            // קריאה ל־BLL שיעדכן את ה־User entity כולל סיסמה אם נשלחה
            userDto.Id = id;
            await _userBLL.Update(userDto);

            return Ok("User updated successfully");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // מחיקת משתמש
    [HttpDelete("delete/{id}")]
    [Authorize(Roles = "manager")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        try
        {
            var user = await _userBLL.GetById(id);
            if (user == null)
            {
                return NotFound("User not found");
            }

            await _userBLL.Delete(id);
            return Ok("User deleted successfully");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
