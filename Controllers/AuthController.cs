using System;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController: ControllerBase
{
    [HttpGet]
    public ActionResult<string> Register()
    {
        return Ok("Hello World");
    }
}
