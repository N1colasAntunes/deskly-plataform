using Deskly.Api.Contratos;
using Deskly.Api.Persistencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Deskly.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize] // Sem token válido, a resposta é 401
public class UsuariosController : ControllerBase
{
    private readonly RepositorioDeUsuarios _usuarios;

    public UsuariosController(RepositorioDeUsuarios usuarios)
    {
        _usuarios = usuarios;
    }

    [HttpGet("eu")]
    [ProducesResponseType<UsuarioResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Eu()
    {
        // O Id vem do token já conferido, nunca da URL ou do corpo
        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(sub, out var id))
            return Unauthorized();

        // Consulta o banco para ter os dados atuais (o cargo pode ter mudado)
        var usuario = await _usuarios.BuscarPorIdAsync(id);

        // Token válido, mas o usuário não existe mais
        if (usuario is null)
            return Unauthorized();

        return Ok(UsuarioResposta.Desde(usuario));
    }
}