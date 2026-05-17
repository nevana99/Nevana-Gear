using NevanaGear.Application.DTOs.Auth;
using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Interfaces;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}
