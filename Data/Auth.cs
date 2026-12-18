using System;

namespace ExpenseTracker.Data;

public class Auth
{
    public Guid UserId{get; set;}
    public string Username{get; set;} = string.Empty;
    public string Email{get; set;} = string.Empty;
    public string HashedPassword{get; set;} = string.Empty;
    public string RefreshToken{get; set;} = string.Empty;
    public DateTime? RefreshExpiryTime{get; set;}
    public string? RotatedRefreshToken{get; set;}

}
