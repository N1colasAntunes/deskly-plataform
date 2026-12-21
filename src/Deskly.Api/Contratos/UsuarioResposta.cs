using Deskly.Core.Entidades;

namespace Deskly.Api.Contratos;

public sealed record UsuarioResposta(Guid Id, string Nome, string Email, string? Cargo, bool EhAdmin)
{
    public static UsuarioResposta Desde(Usuario usuario)
    {
        return new UsuarioResposta(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Cargo?.ToString(),
            usuario.EhAdmin);
    }
}