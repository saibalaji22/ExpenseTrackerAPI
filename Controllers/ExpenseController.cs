using System;
using System.Security.Claims;
using ExpenseTracker.Model;
using ExpenseTracker.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpenseController: ControllerBase
{
    private IExpenseService _expenseService;
    public ExpenseController(IExpenseService expenseService)
    {
        this._expenseService = expenseService;
    }
    [HttpPost("AddExpense")]
  
    public async Task<ActionResult<AddExpenseResponseDTO>> AddExpense([FromBody] AddExpenseRequestDTO addExpenseRequest)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId == null)
        {
            return Unauthorized(new {IsSuccess = false, Message = "User is not authorized"});
        }
        AddExpenseResponseDTO resposne =  await _expenseService.AddExpense(addExpenseRequest,new Guid(userId));
        return Ok(new {IsSuccess = true,Message = "Added new expense", Data = resposne});
    }


    [HttpGet("GetAllExpense")]
    public async Task<ActionResult<IEnumerable<GetAllExpensesDTO>>> GetAllExpense()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId == null)
        {
            return Unauthorized(new {IsSuccess = false, Message = "User not authorized"});
        }
       IEnumerable<GetAllExpensesDTO> response = await _expenseService.GetAllExpense(userId);
       return Ok(new {IsSuccess = true,Message = "Success", Data = response});
    }

}
