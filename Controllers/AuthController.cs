using System;
using System.Formats.Asn1;
using System.Security.Claims;
using ExpenseTracker.Model.DTO;
using ExpenseTracker.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController: ControllerBase
{
    private IAuthService _authService;
    public AuthController(IAuthService _authService)
    {
        this._authService = _authService;
    }
    [HttpPost("Register")]
    public async Task<ActionResult> Register([FromBody] RegisteRequestDTO requestDTO)
    {
        try
        {
            RegisterResponseDTO response = await _authService.Register(requestDTO);
            return Ok(new {IsSuccess = true, Message = "Registration success", Data = response});
        }
        catch(Exception ex)
        {
            return BadRequest(new {IsSuccess = false, Message = ex.Message});
        }
    }
    [HttpPost("Login")]
    public async Task<ActionResult<RegisterResponseDTO>> Login([FromBody] LoginRequestDTO loginRequestDTO)
    {
        try
        {
            RegisterResponseDTO response = await _authService.Login(loginRequestDTO);
            return Ok(new {IsSuccess = true, Message = "Login success", Data = response});
        }
        catch(Exception ex)
        {
            return BadRequest(new {IsSuccess = false, Message = ex.Message});
        }
    }

    [HttpGet("Me")]
    [Authorize]
    public async Task<ActionResult<GetProfileResponseDTO>> GetUserProfile()
    {
        try
        {
            string? userIdFromToken = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userIdFromToken is null)
            {
                return BadRequest(new {IsSuccess = false, Message = "Invalid token"});
            }
            GetProfileResponseDTO response = await _authService.GetProfile(userIdFromToken);
            return Ok(new {IsSuccess = true, Message = "User found", User = response});
        }
        catch(Exception ex)
        {
            return NotFound(new {IsSuccess = false, Message = ex.Message});
        }
    }
    [HttpPost("Refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<RefreshResponseDTO>> RefreshToken([FromBody] RefreshRequestDTO requestDTO)
    {
        try
        {
            RefreshResponseDTO response = await _authService.Refresh(requestDTO);
            return Ok(new {IsSuccess = true, Message = "Refresh success", Data = response});
        }
        catch(Exception ex)
        {
            return BadRequest(new {IsSuccess = false, Message = ex.Message});
        }
    }
    [HttpDelete("DeleteUser")]
    [Authorize]
    public async Task<ActionResult> DeleteUser()
    {
        try
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userId == null)
            {
                return Unauthorized(new {IsSuccess = false, Message = "Invalid token"});
            }
            await _authService.DeleteUser(userId);
            return Ok(new {IsSuccess = true, Message = "User deleted successfully"});
        }
        catch(Exception ex)
        {
            
            return BadRequest(new {IsSuccess = false, Message = ex.Message});
        }
    }
}
