using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NevanaGear.Application.DTOs.Auth;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;

namespace NevanaGear.Infrastructure.Auth;

public sealed class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public AuthResponse CreateToken(User user)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key não foi configurada.");
        var issuer = configuration["Jwt:Issuer"] ?? "NevanaGear";
        var audience = configuration["Jwt:Audience"] ?? "NevanaGear";
        var expiresMinutes = int.TryParse(configuration["Jwt:ExpiresMinutes"], out var value) ? value : 480;
        var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: expiresAt, signingCredentials: credentials);

        return new AuthResponse(
            user.Id,
            user.Name,
            user.Username,
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt);
    }
}
