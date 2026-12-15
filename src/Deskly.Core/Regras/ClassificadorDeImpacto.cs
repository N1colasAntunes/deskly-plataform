using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Deskly.Core.Enums;

namespace Deskly.Core.Regras;

public static class ClassificadorDeImpacto
{
    private static readonly HashSet<string> PalavrasDeImpactoAlto = new()
    {
        "urgente", "urgencia", "emergencia", "critico",
        "parado", "parou", "paralisado", "paralisacao",
        "bloqueado", "indisponivel", "inacessivel", "inoperante",
        "caiu", "invasao", "invadido", "hackeado",
        "ransomware", "virus", "vazamento", "fraude",
        "corrompido", "sequestrado"
    };

    private static readonly HashSet<string> PalavrasDeImpactoMedio = new()
    {
        "lento", "lentidao", "instavel", "instabilidade",
        "travando", "travou", "congelando", "congelou",
        "erro", "erros", "falha", "falhas",
        "falhando", "defeito", "bug", "intermitente",
        "oscilando", "oscilacao", "demorando", "demora",
        "desconectando", "quebrado"
    };

    private static readonly HashSet<string> PalavrasDeImpactoBaixo = new()
    {
        "duvida", "duvidas", "sugestao", "sugestoes",
        "melhoria", "melhorias", "cosmetico", "estetico",
        "informacao", "informacoes", "orientacao", "esclarecimento",
        "curiosidade", "tutorial", "treinamento", "opiniao",
        "recomendacao", "personalizacao", "preferencia", "ajuste",
        "layout", "tema"
    };

    public static Impacto Classificar(string assunto, string descricao)
    {
        ArgumentNullException.ThrowIfNull(assunto);
        ArgumentNullException.ThrowIfNull(descricao);

        var palavras = ExtrairPalavras($"{assunto} {descricao}");

        if (palavras.Overlaps(PalavrasDeImpactoAlto))
            return Impacto.Alto;

        if (palavras.Overlaps(PalavrasDeImpactoMedio))
            return Impacto.Medio;

        if (palavras.Overlaps(PalavrasDeImpactoBaixo))
            return Impacto.Baixo;

        return Impacto.Medio;
    }

    private static HashSet<string> ExtrairPalavras(string texto)
    {
        var normalizado = RemoverAcentos(texto).ToLowerInvariant();

        return Regex.Matches(normalizado, "[a-z0-9]+")
            .Select(m => m.Value)
            .ToHashSet();
    }

    private static string RemoverAcentos(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder();

        foreach (var caractere in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
                resultado.Append(caractere);
        }

        return resultado.ToString();
    }
}