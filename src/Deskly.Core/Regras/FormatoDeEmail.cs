namespace Deskly.Core.Regras;

public static class FormatoDeEmail
{
    private const int TamanhoMaximoTotal = 254;
    private const int TamanhoMaximoDaParteLocal = 64;

    public static bool EhValido(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var texto = email.Trim();

        if (texto.Length > TamanhoMaximoTotal)
            return false;

        var partes = texto.Split('@');

        if (partes.Length != 2)
            return false;

        return ParteLocalEhValida(partes[0]) && DominioEhValido(partes[1]);
    }

    private static bool ParteLocalEhValida(string parteLocal)
    {
        if (parteLocal.Length == 0 || parteLocal.Length > TamanhoMaximoDaParteLocal)
            return false;

        if (parteLocal.StartsWith('.') || parteLocal.EndsWith('.') || parteLocal.Contains(".."))
            return false;

        return !parteLocal.Any(char.IsWhiteSpace);
    }

    private static bool DominioEhValido(string dominio)
    {
        var rotulos = dominio.Split('.');

        if (rotulos.Length < 2)
            return false;

        if (!rotulos.All(RotuloEhValido))
            return false;

        var sufixo = rotulos[^1];

        return sufixo.Length >= 2 && !sufixo.All(char.IsAsciiDigit);
    }

    private static bool RotuloEhValido(string rotulo)
    {
        if (rotulo.Length == 0 || rotulo.StartsWith('-') || rotulo.EndsWith('-'))
            return false;

        return rotulo.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');
    }
}