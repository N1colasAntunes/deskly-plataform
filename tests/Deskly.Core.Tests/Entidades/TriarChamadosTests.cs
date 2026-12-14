using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class TriarChamadoTests
{
    private static Usuario CriarSolicitanteComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var solicitante = new Usuario("Solicitante Teste", "solicitante@teste.com", "hash-da-senha");
        solicitante.DefinirCargo(admin, cargo);
        return solicitante;
    }

    private static Chamado CriarChamadoAberto(Usuario solicitante)
    {
        return new Chamado(solicitante, "Assunto de teste", "Descricao de teste", Prioridade.Media);
    }

    [Fact]
    public void Chamado_aberto_vira_triado()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);

        chamado.Triar(Impacto.Medio);

        Assert.Equal(EstadoChamado.Triado, chamado.Estado);
    }

    [Theory]
    [InlineData(Impacto.Baixo)]
    [InlineData(Impacto.Medio)]
    [InlineData(Impacto.Alto)]
    public void Triar_grava_o_impacto_calculado(Impacto impacto)
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);

        chamado.Triar(impacto);

        Assert.Equal(impacto, chamado.Impacto);
    }

    [Fact]
    public void Triar_nao_altera_a_prioridade_escolhida_pelo_usuario()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Altissima);

        chamado.Triar(Impacto.Baixo);

        Assert.Equal(Prioridade.Altissima, chamado.Prioridade);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    public void Impacto_invalido_e_recusado_e_o_chamado_continua_aberto(int valorInvalido)
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => chamado.Triar((Impacto)valorInvalido));

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
        Assert.Null(chamado.Impacto);
    }

    [Fact]
    public void Chamado_ja_triado_nao_pode_ser_triado_de_novo()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);
        chamado.Triar(Impacto.Baixo);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Triar(Impacto.Alto));

        Assert.Equal(Impacto.Baixo, chamado.Impacto);
    }

    [Fact]
    public void Chamado_cancelado_nao_pode_ser_triado()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        var chamado = CriarChamadoAberto(solicitante);
        chamado.Cancelar(solicitante);

        Assert.Throws<InvalidOperationException>(
            () => chamado.Triar(Impacto.Medio));

        Assert.Equal(EstadoChamado.Cancelado, chamado.Estado);
        Assert.Null(chamado.Impacto);
    }
}