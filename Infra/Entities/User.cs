using System.ComponentModel.DataAnnotations;

namespace dotnetapi.infra.entities;

public class User
{
    public User(string nome, string senha, string email, string perfil)
    {
        Nome = nome;
        Senha = senha;
        Email = email;
        Perfil = perfil;
    }

    [Required]
    [Key]
    public Guid Id { get; init; } = Guid.NewGuid();
    [Required]
    [StringLength(255)]
    [MinLength(3)]
    public string Nome { get; private set; } = default!;
    [Required]
    [MinLength(8)]
    public string Senha { get; private set; } = default!; // hash
    [Required]
    [MinLength(8)]
    [EmailAddress]
    public string Email { get; private set; } = default!;
    [Required]
    public string Perfil { get; private set; } = default!;
}