using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Movie.Contracts;
using MovieApi.Security;

namespace MovieApi.Extensions;

public static class AuthExtensions
{
  public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
  {
    var settings = configuration.GetSection("JwtSettings");
    var secret = settings["Secret"]
      ?? throw new InvalidOperationException("JwtSettings:Secret saknas.");

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
        options.TokenValidationParameters = new TokenValidationParameters
        {
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateLifetime = true,
          ValidateIssuerSigningKey = true,
          ValidIssuer = settings["Issuer"],
          ValidAudience = settings["Audience"],
          IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
        };
      });

    services.AddAuthorization();
    services.AddScoped<ITokenGenerator, JwtTokenGenerator>();

    services.AddSingleton<IPasswordVerifier, PasswordVerifier>();

    return services;
  }
}
