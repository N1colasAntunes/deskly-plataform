using System.Text;

namespace Deskly.Core.Regras;

public static class PoliticaDeSenha
{
    public const int TamanhoMinimo = 8;
    public const int TamanhoMaximo = 64;
    private const int LimiteDeBytesDoBCrypt = 72;

    // Devolve a mensagem do erro, ou null se a senha é válida.
    public static string? Validar(string? senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
            return "A senha é obrigatória.";

        if (senha.Length < TamanhoMinimo)
            return $"A senha deve ter no mínimo {TamanhoMinimo} caracteres.";

        if (senha.Length > TamanhoMaximo)
            return $"A senha deve ter no máximo {TamanhoMaximo} caracteres.";

        if (Encoding.UTF8.GetByteCount(senha) > LimiteDeBytesDoBCrypt)
            return "A senha ocupa espaço demais (limite de 72 bytes). Use menos acentos, emojis ou símbolos.";

        return null;
    }
}