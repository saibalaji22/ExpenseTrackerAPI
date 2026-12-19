using System;
using ExpenseTracker.Data;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Service;


public interface IUserRepositroyService
{
    Task<bool> CheckIfUserWithEmailExistAsync(string email);
    Task<Auth?> GetUserByEmailAddressAsync(string email);
    Task<Auth?> GetUserByUserIdAsync(string userId);
    Task AddNewUserAsync(Auth user);
    Task SaveChangesAsync();
    Task<bool> CheckIfRefreshTokenIsValid(string refreshToken,string userId);
    Task<Auth?> GetUserByRefreshToken(string refreshToken);

    Task DeleteUserByUser(Auth user);

}
public class UserRepositroyService: IUserRepositroyService
{
    public ExpenseDBContext _dbContext;
    public UserRepositroyService(ExpenseDBContext expenseDBContext)
    {
        this._dbContext = expenseDBContext;
    }

    public Task<bool>  CheckIfUserWithEmailExistAsync(string email)
    {
        return _dbContext.Users.AnyAsync((u) => u.Email == email);
    }

    public async Task AddNewUserAsync(Auth user)
    {
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
    }

    public Task<Auth?> GetUserByEmailAddressAsync(string email)
    {
        return _dbContext.Users.FirstOrDefaultAsync((a) => a.Email == email);
    }

    public  async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public Task<Auth?> GetUserByUserIdAsync(string userId)
    {
        return _dbContext.Users.FirstOrDefaultAsync((u) => u.UserId == new Guid(userId));
    }
    
    public async Task<bool> CheckIfRefreshTokenIsValid(string refreshToken,string userId)
    {
        Auth? matchingUser = await _dbContext.Users.FirstOrDefaultAsync((a) => a.RefreshToken == refreshToken);
        
        if(matchingUser == null || matchingUser.UserId != new Guid(userId) || matchingUser.RefreshToken != refreshToken || matchingUser.RefreshExpiryTime < DateTime.UtcNow || matchingUser.RotatedRefreshToken == refreshToken)
        {
            return false;
        }
        return true;
    }

    public async Task<Auth?> GetUserByRefreshToken(string refreshToken)
    {
        Auth? matchingUser = await _dbContext.Users.FirstOrDefaultAsync((a) => a.RefreshToken == refreshToken);
        return matchingUser;
    }


    public async Task DeleteUserByUser(Auth user)
    {
        _dbContext.Users.Remove(user);
        await SaveChangesAsync();
    }

}
