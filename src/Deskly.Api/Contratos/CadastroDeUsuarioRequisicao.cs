namespace Deskly.Api.Contratos;

public sealed record CadastroDeUsuarioRequisicao(string Nome, string Email, string Senha)
{
    // O ToString automático do record imprimiria a senha; aqui ela fica de fora.
    public override string ToString()
    {
        return $"CadastroDeUsuarioRequisicao {{ Nome = {Nome}, Email = {Email} }}";
    }
}