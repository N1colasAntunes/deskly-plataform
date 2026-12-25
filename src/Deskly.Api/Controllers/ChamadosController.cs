using Deskly.Api.Contratos;
using Deskly.Api.Persistencia;
using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Deskly.Api.Controllers;

[ApiController]
[Route("api/chamados")]
[Authorize] // Sem token válido, a resposta é 401
public class ChamadosController : ControllerBase
{
    private readonly RepositorioDeChamados _chamados;
    private readonly RepositorioDeUsuarios _usuarios;

    public ChamadosController(RepositorioDeChamados chamados, RepositorioDeUsuarios usuarios)
    {
        _chamados = chamados;
        _usuarios = usuarios;
    }

    [HttpPost]
    [ProducesResponseType<ChamadoResposta>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Solicitar(SolicitacaoDeChamadoRequisicao requisicao)
    {
        var solicitante = await BuscarUsuarioLogadoAsync();

        if (solicitante is null)
            return Unauthorized();

        // Aceita só o nome da prioridade, e não o número do enum
        var prioridadesAceitas = Enum.GetNames<Prioridade>();

        if (!prioridadesAceitas.Contains(requisicao.Prioridade, StringComparer.OrdinalIgnoreCase))
            return Problem(
                detail: $"Prioridade inválida. Use uma destas: {string.Join(", ", prioridadesAceitas)}.",
                statusCode: StatusCodes.Status400BadRequest);

        var prioridade = Enum.Parse<Prioridade>(requisicao.Prioridade, ignoreCase: true);

        Chamado chamado;

        try
        {
            chamado = new Chamado(solicitante, requisicao.Assunto, requisicao.Descricao, prioridade);
        }
        catch (ArgumentException erro)
        {
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (InvalidOperationException erro)
        {
            // Regra violada: a pessoa não tem cargo definido
            return Problem(detail: erro.Message, statusCode: StatusCodes.Status403Forbidden);
        }

        await _chamados.InserirAsync(chamado);

        return StatusCode(StatusCodes.Status201Created, ChamadoResposta.Desde(chamado));
    }

    private async Task<Usuario?> BuscarUsuarioLogadoAsync()
    {
        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(sub, out var id))
            return null;

        return await _usuarios.BuscarPorIdAsync(id);
    }
}