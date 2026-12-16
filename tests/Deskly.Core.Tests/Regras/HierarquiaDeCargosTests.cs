using Deskly.Core.Enums;
using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class HierarquiaDeCargosTests
{
    [Theory]
    [InlineData(Cargo.Junior, Cargo.Estagiario)]
    [InlineData(Cargo.Senior, Cargo.Junior)]
    [InlineData(Cargo.AltoEscalao, Cargo.Senior)]
    [InlineData(Cargo.AltoEscalao, Cargo.Estagiario)]
    public void Cargo_maior_e_maior_que_o_menor(Cargo candidato, Cargo referencia)
    {
        Assert.True(HierarquiaDeCargos.EhMaiorQue(candidato, referencia));
    }

    [Theory]
    [InlineData(Cargo.Estagiario, Cargo.Junior)]
    [InlineData(Cargo.Junior, Cargo.Senior)]
    [InlineData(Cargo.Senior, Cargo.AltoEscalao)]
    public void Cargo_menor_nao_e_maior_que_o_maior(Cargo candidato, Cargo referencia)
    {
        Assert.False(HierarquiaDeCargos.EhMaiorQue(candidato, referencia));
    }

    [Theory]
    [InlineData(Cargo.Estagiario)]
    [InlineData(Cargo.Pleno)]
    [InlineData(Cargo.AltoEscalao)]
    public void Cargo_igual_nao_e_maior_que_ele_mesmo(Cargo cargo)
    {
        Assert.False(HierarquiaDeCargos.EhMaiorQue(cargo, cargo));
    }

    [Fact]
    public void Candidato_sem_cargo_nunca_e_maior()
    {
        Assert.False(HierarquiaDeCargos.EhMaiorQue(null, Cargo.Estagiario));
    }

    [Fact]
    public void Referencia_sem_cargo_nunca_e_menor()
    {
        Assert.False(HierarquiaDeCargos.EhMaiorQue(Cargo.AltoEscalao, null));
    }

    [Fact]
    public void Dois_sem_cargo_nao_sao_maiores_entre_si()
    {
        Assert.False(HierarquiaDeCargos.EhMaiorQue(null, null));
    }
}