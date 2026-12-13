using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Enums;

public class OrdemDosEnumsTests
{
    [Fact]
    public void Cargo_segue_a_escada_do_menor_ao_maior()
    {
        Assert.True(Cargo.Estagiario < Cargo.Junior);
        Assert.True(Cargo.Junior < Cargo.Pleno);
        Assert.True(Cargo.Pleno < Cargo.Senior);
        Assert.True(Cargo.Senior < Cargo.AltoEscalao);
    }

    [Fact]
    public void Impacto_cresce_de_baixo_para_alto()
    {
        Assert.True(Impacto.Baixo < Impacto.Medio);
        Assert.True(Impacto.Medio < Impacto.Alto);
    }

    [Fact]
    public void Prioridade_cresce_de_pode_esperar_para_altissima()
    {
        Assert.True(Prioridade.PodeEsperar < Prioridade.Baixa);
        Assert.True(Prioridade.Baixa < Prioridade.Media);
        Assert.True(Prioridade.Media < Prioridade.Alta);
        Assert.True(Prioridade.Alta < Prioridade.Altissima);
    }
}