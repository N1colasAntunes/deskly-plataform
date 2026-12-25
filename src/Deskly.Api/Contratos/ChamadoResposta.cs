using Deskly.Core.Entidades;

namespace Deskly.Api.Contratos;

public record ChamadoResposta(
    Guid Id,
    string Assunto,
    string Descricao,
    string Prioridade,
    string? Impacto,
    string Estado,
    DateTime AbertoEm,
    string NomeDeQuemAbriu,
    string CargoDeQuemAbriu,
    Guid? ResponsavelId,
    string? OQueFoiFeito)
{
    public static ChamadoResposta Desde(Chamado chamado)
    {
        return new ChamadoResposta(
            chamado.Id,
            chamado.Assunto,
            chamado.Descricao,
            chamado.Prioridade.ToString(),
            chamado.Impacto?.ToString(),
            chamado.Estado.ToString(),
            chamado.AbertoEm,
            chamado.NomeDeQuemAbriu,
            chamado.CargoDeQuemAbriu.ToString(),
            chamado.ResponsavelId,
            chamado.OQueFoiFeito);
    }
}