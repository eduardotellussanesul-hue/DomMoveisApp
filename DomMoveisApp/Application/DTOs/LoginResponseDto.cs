using System;
using System.Collections.Generic;
using System.Text;
using DomMoveisApp.Application.DTOs;

namespace DomMoveisApp.Application.DTOs;

public class LoginResponseDto
{
    public bool Success { get; set; }
    public LoginDataDto? Data { get; set; }
    public string? Message { get; set; }
}

public class LoginDataDto
{
    public UserDto? User { get; set; }
    public TokensDto? Tokens { get; set; }
}

public class TokensDto
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
}