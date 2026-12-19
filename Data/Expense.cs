using System;

namespace ExpenseTracker.Data;

public class Expense
{
    public Guid ExpenseId{get; set;}
    public string Title{get; set;} = string.Empty;
    public string Notes{get; set;} = string.Empty;
    public decimal Amount{get; set;} = 0;
    public DateTime CreatedAt{get; set;} = DateTime.UtcNow;
    public Guid UserId{get; set;}
    public Auth User{get; set;}
}
