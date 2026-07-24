namespace DomMoveisApp.Domain.Entities;

public class User
{
    public string? Id { get; set; }
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public int Role { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCriacao { get; set; }
}