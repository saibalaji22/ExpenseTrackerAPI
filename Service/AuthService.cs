using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ExpenseTracker.Data;
using ExpenseTracker.Model.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Service;


public interface IAuthService
{
    Task<RegisterResponseDTO> Register(RegisteRequestDTO registerRequest);
    Task<RegisterResponseDTO> Login(LoginRequestDTO loginRequest);
    Task<GetProfileResponseDTO> GetProfile(string userId);
    Task<RefreshResponseDTO> Refresh(RefreshRequestDTO refreshRequest);
    Task DeleteUser(string userId);
}
public class AuthService : IAuthService
{
    private IUserRepositroyService _userRepoService;
    private IConfiguration _configuration;
    public AuthService(IUserRepositroyService userRepoService, IConfiguration configuration)
    {
        this._userRepoService = userRepoService;
        this._configuration = configuration;
    }
    public async Task<RegisterResponseDTO> Register(RegisteRequestDTO registerRequest)
    {
        if(await _userRepoService.CheckIfUserWithEmailExistAsync(registerRequest.Email))
        {
            throw new Exception("User with given email already exist");
        }
        Auth newUser = new Auth()
        {
          Email = registerRequest.Email,
          UserId = Guid.NewGuid(),         
        };
        PasswordHasher<Auth> passwordHasher = new PasswordHasher<Auth>();
        newUser.HashedPassword = passwordHasher.HashPassword(newUser,registerRequest.Password);
        newUser.Username = registerRequest.UserName;
        string jwtToken = GenerateJWTToken(newUser);
        string refreshToken = GenerateRefreshToken();
        newUser.RefreshToken = refreshToken;
        newUser.RefreshExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepoService.AddNewUserAsync(newUser);
       
        return new RegisterResponseDTO(){AccessToken = jwtToken, RefreshToken = refreshToken};
    }

    public async Task<RegisterResponseDTO> Login(LoginRequestDTO loginRequest)
    {
        if(!await _userRepoService.CheckIfUserWithEmailExistAsync(loginRequest.Email))
        {
            throw new Exception("User with given email does not exist");
        }
        Auth? matchingUser = await _userRepoService.GetUserByEmailAddressAsync(loginRequest.Email);

        if(new PasswordHasher<Auth>().VerifyHashedPassword(matchingUser,matchingUser.HashedPassword,loginRequest.Password) == PasswordVerificationResult.Failed)
        {
            throw new Exception("Invalid login credentials");
        }
        string jwtToken = GenerateJWTToken(matchingUser);
        string refreshToken = GenerateRefreshToken();
        matchingUser.RotatedRefreshToken = matchingUser.RefreshToken;
        matchingUser.RefreshToken = refreshToken;
        matchingUser.RefreshExpiryTime = DateTime.UtcNow.AddDays(1);
        await _userRepoService.SaveChangesAsync();
        return new RegisterResponseDTO(){AccessToken = jwtToken,RefreshToken = matchingUser.RefreshToken};

    }

    public  async Task<GetProfileResponseDTO> GetProfile(string userId)
    {
        Auth? matchingUser = await _userRepoService.GetUserByUserIdAsync(userId);
        if(matchingUser == null)
        {
            throw new Exception("User not found");
        }
        return new GetProfileResponseDTO(){Username = matchingUser.Username, Email = matchingUser.Email};
    }
    

    public async Task<RefreshResponseDTO> Refresh(RefreshRequestDTO refreshRequest)
    {
        if(await _userRepoService.CheckIfRefreshTokenIsValid(refreshRequest.RefreshToken,refreshRequest.UserId) == false)
        {
            throw new Exception("Invalid refresh token");
        }
        Auth? matchingUser = await _userRepoService.GetUserByRefreshToken(refreshRequest.RefreshToken);
        if(matchingUser == null)
        {
            throw new Exception("User not found");
        }
        string jwtToken = GenerateJWTToken(matchingUser);
        string RefreshToken = GenerateRefreshToken();
        matchingUser.RotatedRefreshToken = matchingUser.RefreshToken;
        matchingUser.RefreshToken = RefreshToken;
        await _userRepoService.SaveChangesAsync();
        return new RefreshResponseDTO(){RefreshToken = RefreshToken,AccessToken = jwtToken};

    }

    public async  Task DeleteUser(string userId)
    {
        Auth? matchingUser = await _userRepoService.GetUserByUserIdAsync(userId);
        if(matchingUser == null)
        {
            throw new Exception("User not found");
        }
        await _userRepoService.DeleteUserByUser(matchingUser);
    }

    private string GenerateJWTToken(Auth user)
    {
        //Create claims
        List<Claim> claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
            new Claim(ClaimTypes.Name,user.Username),
            new Claim(ClaimTypes.Email,user.Email),
           
        };
        //Create secret key 
        SymmetricSecurityKey symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("SecretKey")));
        //Create signing credentials using key and algorithm
        SigningCredentials signingCredentials = new SigningCredentials(symmetricSecurityKey,SecurityAlgorithms.HmacSha256);
        //create jwt token descriptor
        JwtSecurityToken jwtSecurityTokenDescriptor = new JwtSecurityToken
        (
            issuer: "ExpenseTracker",
            audience: "Users",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: signingCredentials
        );
        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityTokenDescriptor);
    }
    private string GenerateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);
        string refreshToken = Convert.ToBase64String(randomBytes);
        return refreshToken;
    }
}
