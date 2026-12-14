using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class DefinirCargoTests
{
    private static Usuario CriarUsuarioSemCargo()
    {
        return new Usuario("Usuario Teste", "usuario@teste.com", "hash-da-senha");
    }

    private static Usuario CriarAdmin()
    {
        return Usuario.CriarAdmin("Admin Teste", "admin@teste.com", "hash-da-senha");
    }

    private static Usuario CriarUsuarioComCargo(Cargo cargo)
    {
        var usuario = CriarUsuarioSemCargo();
        usuario.DefinirCargo(CriarAdmin(), cargo);
        return usuario;
    }

    [Fact]
    public void Admin_define_o_cargo_de_usuario_sem_cargo()
    {
        var usuario = CriarUsuarioSemCargo();

        usuario.DefinirCargo(CriarAdmin(), Cargo.Pleno);

        Assert.Equal(Cargo.Pleno, usuario.Cargo);
    }

    [Fact]
    public void Cargo_ja_definido_pode_ser_alterado()
    {
        var usuario = CriarUsuarioComCargo(Cargo.Junior);

        usuario.DefinirCargo(CriarAdmin(), Cargo.Senior);

        Assert.Equal(Cargo.Senior, usuario.Cargo);
    }

    [Theory]
    [InlineData(Cargo.Senior)]
    [InlineData(Cargo.AltoEscalao)]
    public void Senior_e_alto_escalao_podem_definir_cargos(Cargo cargoDeQuemDefine)
    {
        var quemDefine = CriarUsuarioComCargo(cargoDeQuemDefine);
        var usuario = CriarUsuarioSemCargo();

        usuario.DefinirCargo(quemDefine, Cargo.Junior);

        Assert.Equal(Cargo.Junior, usuario.Cargo);
    }

    [Theory]
    [InlineData(Cargo.Estagiario)]
    [InlineData(Cargo.Junior)]
    [InlineData(Cargo.Pleno)]
    public void Cargo_abaixo_de_senior_nao_pode_definir_cargos(Cargo cargoDeQuemDefine)
    {
        var quemDefine = CriarUsuarioComCargo(cargoDeQuemDefine);
        var usuario = CriarUsuarioSemCargo();

        Assert.Throws<InvalidOperationException>(
            () => usuario.DefinirCargo(quemDefine, Cargo.Junior));

        Assert.Null(usuario.Cargo);
    }

    [Fact]
    public void Usuario_sem_cargo_definido_nao_pode_definir_cargos()
    {
        var quemDefine = CriarUsuarioSemCargo();
        var usuario = CriarUsuarioSemCargo();

        Assert.Throws<InvalidOperationException>(
            () => usuario.DefinirCargo(quemDefine, Cargo.Junior));

        Assert.Null(usuario.Cargo);
    }

    [Fact]
    public void Cargo_invalido_e_recusado()
    {
        var usuario = CriarUsuarioSemCargo();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => usuario.DefinirCargo(CriarAdmin(), (Cargo)99));

        Assert.Null(usuario.Cargo);
    }

    [Fact]
    public void Quem_define_nao_pode_ser_nulo()
    {
        var usuario = CriarUsuarioSemCargo();

        Assert.Throws<ArgumentNullException>(
            () => usuario.DefinirCargo(null!, Cargo.Junior));
    }
}