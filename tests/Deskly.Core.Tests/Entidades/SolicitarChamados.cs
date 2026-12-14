using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class SolicitarChamadoTests
{
    private static Usuario CriarSolicitanteComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var solicitante = new Usuario("Solicitante Teste", "solicitante@teste.com", "hash-da-senha");
        solicitante.DefinirCargo(admin, cargo);
        return solicitante;
    }

    private static Chamado CriarChamadoValido()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);
        return new Chamado(solicitante, "Assunto de teste", "Descricao de teste", Prioridade.Media);
    }

    [Fact]
    public void Chamado_novo_nasce_aberto()
    {
        var chamado = CriarChamadoValido();

        Assert.Equal(EstadoChamado.Aberto, chamado.Estado);
    }

    [Fact]
    public void Chamado_novo_nasce_sem_impacto()
    {
        var chamado = CriarChamadoValido();

        Assert.Null(chamado.Impacto);
    }

    [Fact]
    public void Chamado_novo_nasce_sem_responsavel_e_sem_resolucao()
    {
        var chamado = CriarChamadoValido();

        Assert.Null(chamado.ResponsavelId);
        Assert.Null(chamado.OQueFoiFeito);
    }

    [Fact]
    public void Chamado_copia_o_nome_de_quem_abriu()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Alta);

        Assert.Equal(solicitante.Nome, chamado.NomeDeQuemAbriu);
    }

    [Fact]
    public void Chamado_copia_o_cargo_de_quem_abriu()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Pleno);

        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Alta);

        Assert.Equal(Cargo.Pleno, chamado.CargoDeQuemAbriu);
    }

    [Fact]
    public void Chamado_guarda_o_id_de_quem_abriu()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Alta);

        Assert.Equal(solicitante.Id, chamado.AbertoPorId);
    }

    [Fact]
    public void Chamado_guarda_a_prioridade_escolhida()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Altissima);

        Assert.Equal(Prioridade.Altissima, chamado.Prioridade);
    }

    [Fact]
    public void Assunto_tem_os_espacos_das_pontas_removidos()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var chamado = new Chamado(solicitante, "  Erro na impressora  ", "Descricao", Prioridade.Media);

        Assert.Equal("Erro na impressora", chamado.Assunto);
    }

    [Fact]
    public void Descricao_tem_os_espacos_das_pontas_removidos()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var chamado = new Chamado(solicitante, "Assunto", "  A impressora nao liga  ", Prioridade.Media);

        Assert.Equal("A impressora nao liga", chamado.Descricao);
    }

    [Fact]
    public void Data_de_abertura_e_o_momento_da_criacao_em_utc()
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        var antes = DateTime.UtcNow;
        var chamado = new Chamado(solicitante, "Assunto", "Descricao", Prioridade.Media);
        var depois = DateTime.UtcNow;

        Assert.InRange(chamado.AbertoEm, antes, depois);
        Assert.Equal(DateTimeKind.Utc, chamado.AbertoEm.Kind);
    }

    [Fact]
    public void Usuario_sem_cargo_definido_nao_pode_solicitar_chamado()
    {
        var semCargo = new Usuario("Sem Cargo", "semcargo@teste.com", "hash-da-senha");

        Assert.Throws<InvalidOperationException>(
            () => new Chamado(semCargo, "Assunto", "Descricao", Prioridade.Media));
    }

    [Fact]
    public void Solicitante_nao_pode_ser_nulo()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Chamado(null!, "Assunto", "Descricao", Prioridade.Media));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Assunto_vazio_ou_em_branco_e_recusado(string? assunto)
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        Assert.Throws<ArgumentException>(
            () => new Chamado(solicitante, assunto!, "Descricao", Prioridade.Media));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Descricao_vazia_ou_em_branco_e_recusada(string? descricao)
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        Assert.Throws<ArgumentException>(
            () => new Chamado(solicitante, "Assunto", descricao!, Prioridade.Media));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    public void Prioridade_invalida_e_recusada(int valorInvalido)
    {
        var solicitante = CriarSolicitanteComCargo(Cargo.Junior);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Chamado(solicitante, "Assunto", "Descricao", (Prioridade)valorInvalido));
    }
}