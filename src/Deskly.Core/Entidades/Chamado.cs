using Deskly.Core.Enums;
using Deskly.Core.Regras;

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

    // Usado só pelo driver do MongoDB para reconstruir um chamado lido do banco.
    private Chamado()
    {
        Assunto = null!;
        Descricao = null!;
        NomeDeQuemAbriu = null!;
    }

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

    public void Triar(Impacto impacto)
    {
        if (Estado != EstadoChamado.Aberto)
            throw new InvalidOperationException("Só um chamado Aberto pode ser triado.");

        if (!Enum.IsDefined(impacto))
            throw new ArgumentOutOfRangeException(nameof(impacto), "O impacto é inválido.");

        Impacto = impacto;
        Estado = EstadoChamado.Triado;
    }

    public void Cancelar(Usuario quemCancela)
    {
        ArgumentNullException.ThrowIfNull(quemCancela);

        if (quemCancela.Id != AbertoPorId)
            throw new InvalidOperationException("Só quem abriu o chamado pode cancelá-lo.");

        if (Estado != EstadoChamado.Aberto && Estado != EstadoChamado.Triado)
            throw new InvalidOperationException("Só é possível cancelar um chamado Aberto ou Triado.");

        Estado = EstadoChamado.Cancelado;
    }

    public void Assumir(Usuario quemAssume)
    {
        ArgumentNullException.ThrowIfNull(quemAssume);

        if (Estado != EstadoChamado.Triado)
            throw new InvalidOperationException("Só é possível assumir um chamado Triado.");

        var abriuOProprioChamado = quemAssume.Id == AbertoPorId;

        var podeAssumir = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: quemAssume.Cargo,
            ehAdmin: quemAssume.EhAdmin,
            cargoDeQuemAbriu: CargoDeQuemAbriu,
            abriuOProprioChamado: abriuOProprioChamado);

        if (!podeAssumir)
            throw new InvalidOperationException("Esta pessoa não pode assumir este chamado.");

        ResponsavelId = quemAssume.Id;
        Estado = EstadoChamado.EmAtendimento;
    }

    public void Resolver(Usuario quemResolve, string oQueFoiFeito)
    {
        ArgumentNullException.ThrowIfNull(quemResolve);

        if (Estado != EstadoChamado.EmAtendimento)
            throw new InvalidOperationException("Só é possível resolver um chamado Em atendimento.");

        if (quemResolve.Id != ResponsavelId)
            throw new InvalidOperationException("Só o responsável pode resolver o chamado.");

        if (string.IsNullOrWhiteSpace(oQueFoiFeito))
            throw new ArgumentException("O que foi feito é obrigatório.", nameof(oQueFoiFeito));

        OQueFoiFeito = oQueFoiFeito.Trim();
        Estado = EstadoChamado.Resolvido;
    }
}