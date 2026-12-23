namespace Deskly.Api.Contratos;

public record LoginRequisicao(string Email, string Senha)
{
    // Evita que a senha apareça em um log por engano
    public override string ToString() => $"LoginRequisicao {{ Email = {Email} }}";
}