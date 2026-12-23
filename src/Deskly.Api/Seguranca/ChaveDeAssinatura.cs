using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Deskly.Api.Seguranca;

public static class ChaveDeAssinatura
{
    private const int TamanhoMinimoEmBytes = 32;

    public static SymmetricSecurityKey Obter(IConfiguration configuracao, IHostEnvironment ambiente)
    {
        var chaveConfigurada = configuracao["Jwt:ChaveSecreta"];

        // 1. Chave configurada (user secrets ou variável de ambiente)
        if (!string.IsNullOrWhiteSpace(chaveConfigurada))
        {
            var bytes = Encoding.UTF8.GetBytes(chaveConfigurada);

            if (bytes.Length < TamanhoMinimoEmBytes)
                throw new InvalidOperationException(
                    $"Jwt:ChaveSecreta precisa ter pelo menos {TamanhoMinimoEmBytes} bytes.");

            return new SymmetricSecurityKey(bytes);
        }

        // 2. Sem chave, em desenvolvimento: gera uma que só existe na memória
        if (ambiente.IsDevelopment())
            return new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64));

        // 3. Sem chave, fora de desenvolvimento: a API não sobe
        throw new InvalidOperationException("Configure Jwt:ChaveSecreta antes de iniciar a API.");
    }
}