using System;
using System.Collections.Generic;
using System.Text;

namespace DomMoveisApp.Application.DTOs;

public class LoginRequestDto
{
    public string? Email { get; set; }
    public string? Senha { get; set; }
}