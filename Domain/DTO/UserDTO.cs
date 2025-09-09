namespace dotnetapi.domain.dto;

public class UserDTO
{
    public UserDTO(string nome, string senha, string email, string perfil)
    {
        Nome = nome;
        Senha = senha;
        Email = email;
        Perfil = perfil;
    }
    
    public string Nome { get; private set; } = default!;
    public string Senha { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Perfil { get; private set; } = default!;
}
