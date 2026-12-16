using Deskly.Core.Entidades;
using Deskly.Core.Enums;

namespace Deskly.Core.Regras;

public static class FilaDeAtendimento
{
    public static IReadOnlyList<Chamado> Montar(IEnumerable<Chamado> chamados)
    {
        ArgumentNullException.ThrowIfNull(chamados);

        return chamados
            .Where(c => c.Estado == EstadoChamado.Triado
                     || c.Estado == EstadoChamado.EmAtendimento)
            .OrderByDescending(c => c.Impacto)
            .ThenByDescending(c => c.Prioridade)
            .ThenBy(c => c.AbertoEm)
            .ToList();
    }
}