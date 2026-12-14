using Deskly.Core.Enums;

namespace Deskly.Core.Entidades;

public class Chamado
{
    public Guid Id { get; private set; }
    public string Assunto { get; private set; }
    public string Descricao { get; private set; }
    public Prioridade Prioridade { get; private set; }
    public Impacto? Impacto { get; private set; }
    public EstadoChamado Estado { get; private set; }
    public DateTime AbertoEm { get; private set; }
    public Guid AbertoPorId { get; private set; }
    public string NomeDeQuemAbriu { get; private set; }
    public Cargo CargoDeQuemAbriu { get; private set; }
    public Guid? ResponsavelId { get; private set; }
    public string? OQueFoiFeito { get; private set; }

    public Chamado(Usuario solicitante, string assunto, string descricao, Prioridade prioridade)
    {
        if (solicitante is null)
            throw new ArgumentNullException(nameof(solicitante));

        if (solicitante.Cargo is null)
            throw new InvalidOperationException("Só quem tem cargo definido pode solicitar um chamado.");

        if (string.IsNullOrWhiteSpace(assunto))
            throw new ArgumentException("O assunto é obrigatório.", nameof(assunto));

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("A descrição é obrigatória.", nameof(descricao));

        if (!Enum.IsDefined(prioridade))
            throw new ArgumentOutOfRangeException(nameof(prioridade), "A prioridade é inválida.");

        Id = Guid.NewGuid();
        Assunto = assunto.Trim();
        Descricao = descricao.Trim();
        Prioridade = prioridade;
        Impacto = null;
        Estado = EstadoChamado.Aberto;
        AbertoEm = DateTime.UtcNow;
        AbertoPorId = solicitante.Id;
        NomeDeQuemAbriu = solicitante.Nome;
        CargoDeQuemAbriu = solicitante.Cargo.Value;
        ResponsavelId = null;
        OQueFoiFeito = null;
    }
}