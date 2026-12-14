using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class ResolverChamadoTests
{
    private static Usuario CriarUsuarioComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var usuario = new Usuario("Usuario Teste", "usuario@teste.com", "hash-da-senha");
        usuario.DefinirCargo(admin, cargo);
        return usuario;
    }

    private static Usuario CriarAdminSemCargo()
    {
        return Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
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

    private static Chamado CriarChamadoEmAtendimento(Usuario solicitante, Usuario responsavel)
    {
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Assumir(responsavel);
        return chamado;
    }

    [Fact]
    public void Responsavel_resolve_chamado_em_atendimento()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        chamado.Resolver(atendente, "Servico reiniciado");

        Assert.Equal(EstadoChamado.Resolvido, chamado.Estado);
    }

    [Fact]
    public void Resolver_grava_o_que_foi_feito_sem_espacos_nas_pontas()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        chamado.Resolver(atendente, "  Servico reiniciado  ");

        Assert.Equal("Servico reiniciado", chamado.OQueFoiFeito);
    }

    [Fact]
    public void Outra_pessoa_nao_resolve_mesmo_com_cargo_superior()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var outraPessoa = CriarUsuarioComCargo(Cargo.Senior);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(outraPessoa, "Servico reiniciado"));

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Admin_que_nao_e_o_responsavel_nao_resolve()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var admin = CriarAdminSemCargo();
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(admin, "Servico reiniciado"));

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Resolver_exige_o_que_foi_feito(string? oQueFoiFeito)
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        Assert.Throws<ArgumentException>(
            () => chamado.Resolver(atendente, oQueFoiFeito!));

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Chamado_aberto_nao_pode_ser_resolvido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(atendente, "Servico reiniciado"));

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Chamado_triado_nao_pode_ser_resolvido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(atendente, "Servico reiniciado"));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Chamado_resolvido_nao_pode_ser_resolvido_de_novo()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);
        chamado.Resolver(atendente, "Servico reiniciado");

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(atendente, "Outro texto"));

        Assert.Equal(EstadoChamado.Resolvido, chamado.Estado);
        Assert.Equal("Servico reiniciado", chamado.OQueFoiFeito);
    }

    [Fact]
    public void Chamado_cancelado_nao_pode_ser_resolvido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Cancelar(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Resolver(atendente, "Servico reiniciado"));

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Quem_resolve_nao_pode_ser_nulo()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoEmAtendimento(solicitante, atendente);

        Assert.Throws<ArgumentNullException>(
            () => chamado.Resolver(null!, "Servico reiniciado"));
    }
}