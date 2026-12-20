using BCryptNet = BCrypt.Net.BCrypt;

namespace Deskly.Api.Seguranca;

public static class HashDeSenha
{
    private const int FatorDeCusto = 12;

    public static string Gerar(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("A senha é obrigatória.", nameof(senha));

        return BCryptNet.HashPassword(senha, FatorDeCusto);
    }

    public static bool Conferir(string senha, string hash)
    {
        if (string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("A senha é obrigatória.", nameof(senha));

        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("O hash é obrigatório.", nameof(hash));

        return BCryptNet.Verify(senha, hash);
    }
}