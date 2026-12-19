using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Model;

public class AddExpenseRequestDTO
{
    [Required(AllowEmptyStrings = false)]
    public string? Title{get; set;}
    [Required(AllowEmptyStrings = false)]
    public string? Notes{get; set;}
    [Required]
    public decimal Amount{get; set;}
    
}

public class AddExpenseResponseDTO
{
    public string? ExpenseId{get; set;}
}

public class GetAllExpensesDTO
{
   
    public string? ExpenseId{get; set;}
    public string? Title{get; set;}
   
    public string? Notes{get; set;}
  
    public decimal Amount{get; set;}
    public DateTime CreatedAt{get; set;}
}