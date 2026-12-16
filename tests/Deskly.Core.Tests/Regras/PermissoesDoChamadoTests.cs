using Deskly.Core.Enums;
using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class PermissoesDoChamadoTests
{
    [Theory]
    [InlineData(Cargo.Pleno, Cargo.Junior)]
    [InlineData(Cargo.Senior, Cargo.Estagiario)]
    [InlineData(Cargo.AltoEscalao, Cargo.Senior)]
    public void Cargo_maior_que_o_de_quem_abriu_pode_assumir(Cargo quemAssume, Cargo quemAbriu)
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: quemAssume,
            ehAdmin: false,
            cargoDeQuemAbriu: quemAbriu,
            abriuOProprioChamado: false);

        Assert.True(resultado);
    }

    [Theory]
    [InlineData(Cargo.Junior, Cargo.Junior)]
    [InlineData(Cargo.Estagiario, Cargo.Pleno)]
    [InlineData(Cargo.Pleno, Cargo.AltoEscalao)]
    public void Cargo_igual_ou_menor_nao_pode_assumir(Cargo quemAssume, Cargo quemAbriu)
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: quemAssume,
            ehAdmin: false,
            cargoDeQuemAbriu: quemAbriu,
            abriuOProprioChamado: false);

        Assert.False(resultado);
    }

    [Fact]
    public void Quem_nao_tem_cargo_definido_nao_pode_assumir()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: null,
            ehAdmin: false,
            cargoDeQuemAbriu: Cargo.Estagiario,
            abriuOProprioChamado: false);

        Assert.False(resultado);
    }

    [Fact]
    public void Chamado_de_quem_abriu_sem_cargo_nao_pode_ser_assumido_por_nao_admin()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: Cargo.AltoEscalao,
            ehAdmin: false,
            cargoDeQuemAbriu: null,
            abriuOProprioChamado: false);

        Assert.False(resultado);
    }

    [Fact]
    public void Admin_pode_assumir_chamado_de_cargo_maior()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: Cargo.Junior,
            ehAdmin: true,
            cargoDeQuemAbriu: Cargo.AltoEscalao,
            abriuOProprioChamado: false);

        Assert.True(resultado);
    }

    [Fact]
    public void Admin_sem_cargo_definido_pode_assumir()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: null,
            ehAdmin: true,
            cargoDeQuemAbriu: Cargo.AltoEscalao,
            abriuOProprioChamado: false);

        Assert.True(resultado);
    }

    [Fact]
    public void Admin_nao_pode_assumir_o_proprio_chamado()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: Cargo.AltoEscalao,
            ehAdmin: true,
            cargoDeQuemAbriu: Cargo.AltoEscalao,
            abriuOProprioChamado: true);

        Assert.False(resultado);
    }

    [Fact]
    public void Ninguem_assume_o_proprio_chamado_mesmo_com_cargo_maior()
    {
        var resultado = PermissoesDoChamado.PodeAssumir(
            cargoDeQuemAssume: Cargo.AltoEscalao,
            ehAdmin: false,
            cargoDeQuemAbriu: Cargo.Estagiario,
            abriuOProprioChamado: true);

        Assert.False(resultado);
    }
}