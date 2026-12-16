using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class FilaDeAtendimentoTests
{
    private static Usuario CriarUsuarioComCargo(Cargo cargo)
    {
        var admin = Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
        var usuario = new Usuario("Usuario Teste", "usuario@teste.com", "hash-da-senha");
        usuario.DefinirCargo(admin, cargo);
        return usuario;
    }

    private static Chamado CriarChamadoAberto(Usuario solicitante, Prioridade prioridade = Prioridade.Media)
    {
        var chamado = new Chamado(solicitante, "Assunto de teste", "Descricao de teste", prioridade);
        Thread.Sleep(20);
        return chamado;
    }

    private static Chamado CriarChamadoTriado(Usuario solicitante, Prioridade prioridade, Impacto impacto)
    {
        var chamado = CriarChamadoAberto(solicitante, prioridade);
        chamado.Triar(impacto);
        return chamado;
    }

    private static Chamado CriarChamadoTriado(Prioridade prioridade, Impacto impacto)
    {
        return CriarChamadoTriado(CriarUsuarioComCargo(Cargo.Junior), prioridade, impacto);
    }

    private static Chamado CriarChamadoEmAtendimento(Usuario solicitante, Prioridade prioridade, Impacto impacto)
    {
        var chamado = CriarChamadoTriado(solicitante, prioridade, impacto);
        chamado.Assumir(CriarUsuarioComCargo(Cargo.Pleno));
        return chamado;
    }

    private static Chamado CriarChamadoEmAtendimento(Prioridade prioridade, Impacto impacto)
    {
        return CriarChamadoEmAtendimento(CriarUsuarioComCargo(Cargo.Junior), prioridade, impacto);
    }

    [Fact]
    public void Fila_inclui_chamados_triados_e_em_atendimento()
    {
        var triado = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);
        var emAtendimento = CriarChamadoEmAtendimento(Prioridade.Media, Impacto.Medio);

        var fila = FilaDeAtendimento.Montar(new[] { triado, emAtendimento });

        Assert.Equal(2, fila.Count);
        Assert.Contains(triado, fila);
        Assert.Contains(emAtendimento, fila);
    }

    [Fact]
    public void Fila_nao_inclui_abertos_cancelados_e_resolvidos()
    {
        var solicitante = CriarUsuarioComCargo(Cargo.Junior);
        var atendente = CriarUsuarioComCargo(Cargo.Pleno);

        var aberto = CriarChamadoAberto(solicitante);

        var cancelado = CriarChamadoTriado(solicitante, Prioridade.Media, Impacto.Medio);
        cancelado.Cancelar(solicitante);

        var resolvido = CriarChamadoTriado(solicitante, Prioridade.Media, Impacto.Medio);
        resolvido.Assumir(atendente);
        resolvido.Resolver(atendente, "Servico reiniciado");

        var fila = FilaDeAtendimento.Montar(new[] { aberto, cancelado, resolvido });

        Assert.Empty(fila);
    }

    [Fact]
    public void Maior_impacto_vem_primeiro()
    {
        var baixo = CriarChamadoTriado(Prioridade.Media, Impacto.Baixo);
        var alto = CriarChamadoTriado(Prioridade.Media, Impacto.Alto);
        var medio = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);

        var fila = FilaDeAtendimento.Montar(new[] { baixo, alto, medio });

        Assert.Equal(new[] { alto, medio, baixo }, fila);
    }

    [Fact]
    public void Impacto_vence_prioridade()
    {
        var medioAltissima = CriarChamadoTriado(Prioridade.Altissima, Impacto.Medio);
        var altoPodeEsperar = CriarChamadoTriado(Prioridade.PodeEsperar, Impacto.Alto);

        var fila = FilaDeAtendimento.Montar(new[] { medioAltissima, altoPodeEsperar });

        Assert.Equal(new[] { altoPodeEsperar, medioAltissima }, fila);
    }

    [Fact]
    public void Prioridade_desempata_chamados_com_o_mesmo_impacto()
    {
        var baixa = CriarChamadoTriado(Prioridade.Baixa, Impacto.Medio);
        var altissima = CriarChamadoTriado(Prioridade.Altissima, Impacto.Medio);
        var media = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);

        var fila = FilaDeAtendimento.Montar(new[] { baixa, altissima, media });

        Assert.Equal(new[] { altissima, media, baixa }, fila);
    }

    [Fact]
    public void Prioridade_vence_data()
    {
        var antigoBaixa = CriarChamadoTriado(Prioridade.Baixa, Impacto.Medio);
        var novoAlta = CriarChamadoTriado(Prioridade.Alta, Impacto.Medio);

        var fila = FilaDeAtendimento.Montar(new[] { antigoBaixa, novoAlta });

        Assert.Equal(new[] { novoAlta, antigoBaixa }, fila);
    }

    [Fact]
    public void Mais_antigo_vem_primeiro_com_mesmo_impacto_e_prioridade()
    {
        var antigo = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);
        var meio = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);
        var novo = CriarChamadoTriado(Prioridade.Media, Impacto.Medio);

        var fila = FilaDeAtendimento.Montar(new[] { novo, antigo, meio });

        Assert.Equal(new[] { antigo, meio, novo }, fila);
    }

    [Fact]
    public void Lista_vazia_resulta_em_fila_vazia()
    {
        var fila = FilaDeAtendimento.Montar(new List<Chamado>());

        Assert.Empty(fila);
    }

    [Fact]
    public void Chamados_nulos_lanca_excecao()
    {
        Assert.Throws<ArgumentNullException>(
            () => FilaDeAtendimento.Montar(null!));
    }
}