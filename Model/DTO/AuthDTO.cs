using System;
using System.ComponentModel.DataAnnotations;
namespace ExpenseTracker.Model.DTO;

public class RegisteRequestDTO
{
    [Required(AllowEmptyStrings = false)]
    public string? UserName{get; set;}
    [Required(AllowEmptyStrings = false)]
    [EmailAddress]
    public string? Email{get; set;}
    [Required(AllowEmptyStrings = false)]
    public string? Password{get; set;}
    [Required(AllowEmptyStrings = false)]
    [Compare("Password",ErrorMessage = "Confirm password does not match with password")]
    public string? ConfirmPassword{get; set;}
}

public class RegisterResponseDTO
{
    public string? AccessToken{get; set;}
    public string? RefreshToken{get; set;}
}

public class LoginRequestDTO
{
    [Required(AllowEmptyStrings = false)]
    [EmailAddress]
    public string Email{get; set;}
    [Required(AllowEmptyStrings = false)]
    public string Password{get; set;}
}

public class GetProfileResponseDTO
{
    public string Username{get; set;}
    public string Email{get; set;}
    
}


public class RefreshRequestDTO
{
    public string UserId{get; set;}
    public string RefreshToken{get; set;}
}

public class RefreshResponseDTO
{
    public string AccessToken{get; set;}
    public string RefreshToken{get; set;}
}
