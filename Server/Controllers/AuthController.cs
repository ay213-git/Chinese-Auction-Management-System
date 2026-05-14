using AutoMapper;
using EF_core.Models;
using EF_core.Models.DTO;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserBLL _userBLL;
    private readonly JwtService _jwtService;
    private readonly IMapper _mapper;
    public AuthController(IUserBLL userBLL, JwtService jwtService, IMapper mapper)
    {
        _mapper = mapper;
        _userBLL = userBLL;
        _jwtService = jwtService;
    }
   [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginDTO loginDto)
    {
        try
        {   
            var user = await _userBLL.ValidateLogin(loginDto.Email, loginDto.Password);

            if (user == null)
            {
                return Unauthorized("Invalid credentials");
            }

            var token = _jwtService.GenerateToken(user);
            return Ok(new { Token = token });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

}