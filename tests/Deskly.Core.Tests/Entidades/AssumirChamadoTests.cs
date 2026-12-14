using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class AssumirChamadoTests
{
    private static Usuario CriarUsuarioComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var usuario = new Usuario("Usuario Teste", "usuario@teste.com", "hash-da-senha");
        usuario.DefinirCargo(admin, cargo);
        return usuario;
    }

    private static Usuario CriarUsuarioSemCargo()
    {
        return new Usuario("Sem Cargo", "semcargo@teste.com", "hash-da-senha");
    }

    private static Usuario CriarAdminSemCargo()
    {
        return Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
    }

    private static Usuario CriarAdminComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Com Cargo", "admin.cargo@teste.com", "hash-da-senha");
        var outroAdmin = Usuario.CriarAdmin("Outro Admin", "outro.admin@teste.com", "hash-da-senha");
        admin.DefinirCargo(outroAdmin, cargo);
        return admin;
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
    public void Quem_tem_cargo_maior_assume_chamado_triado()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);

        chamado.Assumir(atendente);

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
    }

    [Fact]
    public void Quem_assume_vira_o_responsavel()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);

        chamado.Assumir(atendente);

        Assert.Equal(atendente.Id, chamado.ResponsavelId);
    }

    [Fact]
    public void Admin_assume_chamado_de_outra_pessoa()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var admin = CriarAdminSemCargo();
        var chamado = CriarChamadoTriado(solicitante);

        chamado.Assumir(admin);

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
        Assert.Equal(admin.Id, chamado.ResponsavelId);
    }

    [Fact]
    public void Quem_tem_o_mesmo_cargo_nao_assume()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Pleno);
        var colega = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(colega));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Quem_tem_cargo_menor_nao_assume()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Pleno);
        var estagiario = CriarUsuarioComCargo(Cargo.Estagiario);
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(estagiario));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Quem_tem_cargo_nao_definido_nao_assume()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Estagiario);
        var semCargo = CriarUsuarioSemCargo();
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(semCargo));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Ninguem_assume_o_proprio_chamado()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Senior);
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(solicitante));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Admin_nao_assume_o_proprio_chamado()
    {
        var admin = CriarAdminComCargo(Cargo.Junior);
        var chamado = CriarChamadoTriado(admin);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(admin));

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Chamado_aberto_nao_pode_ser_assumido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(atendente));

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Chamado_em_atendimento_nao_pode_ser_assumido_por_outra_pessoa()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var outraPessoa = CriarUsuarioComCargo(Cargo.Senior);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Assumir(atendente);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(outraPessoa));

        Assert.Equal(EstadoChamado.EmAtendimento, chamado.Estado);
        Assert.Equal(atendente.Id, chamado.ResponsavelId);
    }

    [Fact]
    public void Chamado_cancelado_nao_pode_ser_assumido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Cancelar(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(atendente));

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Chamado_resolvido_nao_pode_ser_assumido()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);
        var outraPessoa = CriarUsuarioComCargo(Cargo.Senior);
        var chamado = CriarChamadoTriado(solicitante);
        chamado.Assumir(atendente);
        chamado.Resolver(atendente, "Servico reiniciado");

        Assert.Throws<InvalidOperationException>(
            () => chamado.Assumir(outraPessoa));

        Assert.Equal(EstadoChamado.Resolvido, chamado.Estado);
        Assert.Equal(atendente.Id, chamado.ResponsavelId);
    }

    [Fact]
    public void Quem_assume_nao_pode_ser_nulo()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var chamado = CriarChamadoTriado(solicitante);

        Assert.Throws<ArgumentNullException>(
            () => chamado.Assumir(null!));
    }
}