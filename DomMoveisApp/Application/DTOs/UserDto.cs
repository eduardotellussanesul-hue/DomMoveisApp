using System;
using System.Collections.Generic;
using System.Text;

namespace DomMoveisApp.Application.DTOs
{
    public class UserDto
    {
        public string? Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public int Role { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? UltimoAcesso { get; set; }
        public string? RoleName { get; set; }
        public string? RoleIcon { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsManager { get; set; }
        public bool IsSeller { get; set; }
    }

}
