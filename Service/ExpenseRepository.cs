using System;
using ExpenseTracker.Data;
using ExpenseTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Service;


public interface IExpenseRepository
{
    Task<AddExpenseResponseDTO> AddExpense(AddExpenseRequestDTO expenseRequestDTO,Guid userId);
    Task<IEnumerable<GetAllExpensesDTO>> GetAllExpense(Guid userId);
}
public class ExpenseRepository : IExpenseRepository
{
    private ExpenseDBContext _expenseDBContext;
    public ExpenseRepository(ExpenseDBContext expenseDBContext)
    {
        this._expenseDBContext = expenseDBContext;
    }
    public async Task<AddExpenseResponseDTO> AddExpense(AddExpenseRequestDTO expenseRequestDTO,Guid userId)
    {
        Expense newExpense = new Expense()
        {
            ExpenseId = Guid.NewGuid(),
            Title = expenseRequestDTO.Title,
            Notes = expenseRequestDTO.Notes,
            Amount = expenseRequestDTO.Amount,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };
        _expenseDBContext.Expenses.Add(newExpense);
        await  _expenseDBContext.SaveChangesAsync();
        return new AddExpenseResponseDTO(){ExpenseId =  newExpense.ExpenseId.ToString()};
    }
    public async  Task<IEnumerable<GetAllExpensesDTO>> GetAllExpense(Guid userId)
    {
       IQueryable<GetAllExpensesDTO> allExpenses =  _expenseDBContext.Expenses.Where(e => e.UserId == userId).Select(e =>
       
           new GetAllExpensesDTO()
           {
               ExpenseId = e.ExpenseId.ToString(),
               Title = e.Title,
               Notes = e.Notes,
               Amount = e.Amount,   
               CreatedAt = e.CreatedAt
           }
       );
       return await allExpenses.ToListAsync();
    }
    
}

