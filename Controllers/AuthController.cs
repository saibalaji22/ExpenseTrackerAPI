using System;
using ExpenseTracker.Model.DTO;
using ExpenseTracker.Service;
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
}
