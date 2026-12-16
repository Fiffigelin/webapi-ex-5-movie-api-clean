using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Movie.Contracts;
using Movie.Core.DTOs.Auth;

namespace MovieApi.Security;

public class JwtTokenGenerator(IConfiguration configuration) : ITokenGenerator
{
  public TokenDto Generate(string email, string role)
  {
    var settings = configuration.GetSection("JwtSettings");
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["Secret"]!));
    var expires = DateTime.UtcNow.AddMinutes(30);

    var token = new JwtSecurityToken(
      issuer: settings["Issuer"],
      audience: settings["Audience"],
      claims: [new Claim(ClaimTypes.Name, email), new Claim(ClaimTypes.Role, role)],
      expires: expires,
      signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

    return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), expires);
  }
}
