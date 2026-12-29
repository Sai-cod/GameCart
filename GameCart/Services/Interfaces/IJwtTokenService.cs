namespace GameCart.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(string windowsUsername, string role);
}