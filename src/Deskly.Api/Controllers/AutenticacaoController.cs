using Deskly.Api.Contratos;
using Deskly.Api.Persistencia;
using Deskly.Api.Seguranca;
using Deskly.Core.Entidades;
using Deskly.Core.Regras;
using Microsoft.AspNetCore.Mvc;

namespace Deskly.Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
public class AutenticacaoController : ControllerBase
{
    private readonly RepositorioDeUsuarios _usuarios;

    public AutenticacaoController(RepositorioDeUsuarios usuarios)
    {
        _usuarios = usuarios;
    }

    [HttpPost("cadastro")]
    [ProducesResponseType<UsuarioResposta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar(CadastroDeUsuarioRequisicao requisicao)
    {
        if (!FormatoDeEmail.EhValido(requisicao.Email))
            return DadosInvalidos("O e-mail é inválido.");

        var erroDaSenha = PoliticaDeSenha.Validar(requisicao.Senha);
        if (erroDaSenha is not null)
            return DadosInvalidos(erroDaSenha);

        var senhaHash = HashDeSenha.Gerar(requisicao.Senha);

        Usuario usuario;
        try
        {
            usuario = new Usuario(requisicao.Nome, requisicao.Email, senhaHash);
        }
        catch (ArgumentException erro)
        {
            return DadosInvalidos(erro.Message);
        }

        var gravou = await _usuarios.InserirAsync(usuario);
        if (!gravou)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "E-mail já cadastrado.",
                detail: "Já existe um usuário com este e-mail.");
        }

        return StatusCode(StatusCodes.Status201Created, UsuarioResposta.Desde(usuario));
    }

    private IActionResult DadosInvalidos(string detalhe)
    {
        return Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Dados inválidos.",
            detail: detalhe);
    }
}