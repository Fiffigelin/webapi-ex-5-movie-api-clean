using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Auth;

namespace Movie.Data.Security;

public class JwtTokenGenerator : ITokenGenerator
{
  private readonly IConfiguration _configuration;

  public JwtTokenGenerator(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public TokenDto Generate(Guid userId, string email, string role)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");

    var secret = jwtSettings["Secret"]!;
    var issuer = jwtSettings["Issuer"]!;
    var audience = jwtSettings["Audience"]!;

    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(secret));

    var credentials = new SigningCredentials(
        key,
        SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

    var expires = DateTime.UtcNow.AddHours(2);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: expires,
        signingCredentials: credentials);

    var tokenString = new JwtSecurityTokenHandler()
        .WriteToken(token);

    return new TokenDto(tokenString, expires);
  }
}