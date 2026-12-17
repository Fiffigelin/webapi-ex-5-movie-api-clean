using System;

namespace Movie.Core.DTOs.Auth;

public record TokenDto(string Token, DateTime ExpiresAt);
