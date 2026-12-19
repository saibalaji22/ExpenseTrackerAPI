using System;
using ExpenseTracker.Model;

namespace ExpenseTracker.Service;

public interface IExpenseService
{
    Task<AddExpenseResponseDTO> AddExpense(AddExpenseRequestDTO expenseRequestDTO,Guid userId);
    Task<IEnumerable<GetAllExpensesDTO>> GetAllExpense(string userId);
}
public class ExpenseService: IExpenseService
{
    private IExpenseRepository _expenseRepository;
    public ExpenseService(IExpenseRepository expenseRepository)
    {
        this._expenseRepository = expenseRepository;
    }
    public async  Task<AddExpenseResponseDTO> AddExpense(AddExpenseRequestDTO expenseRequestDTO,Guid userId)
    {
        AddExpenseResponseDTO addExpenseResponseDTO = await _expenseRepository.AddExpense(expenseRequestDTO,userId);
        return addExpenseResponseDTO;
    }

    public async  Task<IEnumerable<GetAllExpensesDTO>> GetAllExpense(string userId)
    {
        IEnumerable<GetAllExpensesDTO> allExpenses = await _expenseRepository.GetAllExpense(new Guid(userId));
        return allExpenses;
    }

}
