using Deskly.Core.Entidades;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Deskly.Api.Seguranca;

public class GeradorDeToken
{
    private readonly SymmetricSecurityKey _chave;
    private readonly int _expiracaoEmMinutos;

    public GeradorDeToken(SymmetricSecurityKey chave, IConfiguration configuracao)
    {
        _chave = chave;
        // Se não houver valor na configuração, vale 60 minutos
        _expiracaoEmMinutos = configuracao.GetValue("Jwt:ExpiracaoEmMinutos", 60);
    }

    public string Gerar(Usuario usuario)
    {
        var descricao = new SecurityTokenDescriptor
        {
            // Os dados do token: só quem é a pessoa
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = usuario.Id.ToString()
            },
            Expires = DateTime.UtcNow.AddMinutes(_expiracaoEmMinutos),
            SigningCredentials = new SigningCredentials(_chave, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descricao);
    }
}