using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class CancelarChamadoTests
{
    private static Usuario CriarUsuarioComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var usuario = new Usuario("Usuario Teste", "usuario@teste.com", "hash-da-senha");
        usuario.DefinirCargo(admin, cargo);
        return usuario;
    }

    private static Chamado CriarChamadoAberto(Usuario solicitante)
    {
        return new Chamado(solicitante, "Assunto de teste", "Descricao de teste", Prioridade.Media);
    }

    private static Chamado CriarChamadoTriado(Usuario solicitante)
    {
        var chamado = CriarChamadoAberto(solicitante);
        chamado.Triar(Impacto.Medio);
        return chamado;
    }

    [Fact]
    public void Quem_abriu_cancela_chamado_aberto()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);

        chamado.Cancelar(solicitante);

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
    }

    [Fact]
    public void Quem_abriu_cancela_chamado_triado()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var chamado = CriarChamadoTriado(solicitante);

        chamado.Cancelar(solicitante);

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
    }

    [Fact]
    public void Outra_pessoa_nao_cancela_o_chamado_mesmo_com_cargo_superior()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var outraPessoa = CriarUsuarioComCargo(Cargo.Senior);
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Cancelar(outraPessoa));

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
    }

    [Fact]
    public void Admin_nao_cancela_chamado_de_outra_pessoa()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Cancelar(admin));

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
    }

    [Fact]
    public void Chamado_em_atendimento_nao_pode_ser_cancelado()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Assumir(atendente);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Cancelar(solicitante));

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
    }

    [Fact]
    public void Chamado_resolvido_nao_pode_ser_cancelado()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Assumir(atendente);
        chamado.Resolver(atendente, "Servico reiniciado");

        Assert.Throws<InvalidOperationException>(
            () => chamado.Cancelar(solicitante));

        Assert.Equal(EstadoChamado.Resolvido, chamado.Estado);
    }

    [Fact]
    public void Chamado_cancelado_nao_pode_ser_cancelado_de_novo()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);
        chamado.Cancelar(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Cancelar(solicitante));

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
    }

    [Fact]
    public void Quem_cancela_nao_pode_ser_nulo()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<ArgumentNullException>(
            () => chamado.Cancelar(null!));
    }
}