using Deskly.Core.Enums;
using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class ClassificadorDeImpactoTests
{
    [Theory]
    [InlineData("urgente")]
    [InlineData("bloqueado")]
    [InlineData("ransomware")]
    [InlineData("invasao")]
    public void Palavra_de_impacto_alto_classifica_como_alto(string palavra)
    {
        var impacto = ClassificadorDeImpacto.Classificar($"Chamado {palavra}", "Descricao generica");

        Assert.Equal(Impacto.Alto, impacto);
    }

    [Theory]
    [InlineData("lento")]
    [InlineData("travou")]
    [InlineData("falha")]
    [InlineData("intermitente")]
    public void Palavra_de_impacto_medio_classifica_como_medio(string palavra)
    {
        var impacto = ClassificadorDeImpacto.Classificar($"Chamado {palavra}", "Descricao generica");

        Assert.Equal(Impacto.Medio, impacto);
    }

    [Theory]
    [InlineData("duvida")]
    [InlineData("sugestao")]
    [InlineData("tutorial")]
    [InlineData("layout")]
    public void Palavra_de_impacto_baixo_classifica_como_baixo(string palavra)
    {
        var impacto = ClassificadorDeImpacto.Classificar($"Chamado {palavra}", "Descricao generica");

        Assert.Equal(Impacto.Baixo, impacto);
    }

    [Fact]
    public void Sem_palavra_chave_o_impacto_e_medio()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Troca de monitor", "Preciso de um monitor novo");

        Assert.Equal(Impacto.Medio, impacto);
    }

    [Fact]
    public void Textos_vazios_resultam_em_impacto_medio()
    {
        var impacto = ClassificadorDeImpacto.Classificar("", "");

        Assert.Equal(Impacto.Medio, impacto);
    }

    [Fact]
    public void Palavra_so_na_descricao_tambem_conta()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Acesso ao sistema", "O sistema esta parado desde ontem");

        Assert.Equal(Impacto.Alto, impacto);
    }

    [Fact]
    public void Alto_vence_medio_e_baixo()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Duvida sobre erro", "Sistema parado");

        Assert.Equal(Impacto.Alto, impacto);
    }

    [Fact]
    public void Medio_vence_baixo()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Duvida sobre erro", "Aparece uma mensagem");

        Assert.Equal(Impacto.Medio, impacto);
    }

    [Fact]
    public void Maiusculas_sao_ignoradas()
    {
        var impacto = ClassificadorDeImpacto.Classificar("SISTEMA PARADO", "Descricao generica");

        Assert.Equal(Impacto.Alto, impacto);
    }

    [Theory]
    [InlineData("Indisponível", Impacto.Alto)]
    [InlineData("INVASÃO", Impacto.Alto)]
    [InlineData("Dúvida", Impacto.Baixo)]
    public void Acentos_sao_ignorados(string assunto, Impacto esperado)
    {
        var impacto = ClassificadorDeImpacto.Classificar(assunto, "Descricao generica");

        Assert.Equal(esperado, impacto);
    }

    [Fact]
    public void Pontuacao_nao_atrapalha_o_casamento()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Servidor parado!", "Ninguem acessa.");

        Assert.Equal(Impacto.Alto, impacto);
    }

    [Fact]
    public void Palavra_dentro_de_outra_palavra_nao_conta()
    {
        var impacto = ClassificadorDeImpacto.Classificar("Preciso urgentemente de ajuda", "Descricao generica");

        Assert.Equal(Impacto.Medio, impacto);
    }

    [Fact]
    public void Assunto_nulo_lanca_excecao()
    {
        Assert.Throws<ArgumentNullException>(
            () => ClassificadorDeImpacto.Classificar(null!, "Descricao generica"));
    }

    [Fact]
    public void Descricao_nula_lanca_excecao()
    {
        Assert.Throws<ArgumentNullException>(
            () => ClassificadorDeImpacto.Classificar("Assunto generico", null!));
    }
}