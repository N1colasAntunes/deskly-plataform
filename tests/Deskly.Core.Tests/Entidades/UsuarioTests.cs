using Deskly.Core.Entidades;
using Xunit;

namespace Deskly.Core.Tests.Entidades;

public class UsuarioTests
{
    [Fact]
    public void Usuario_novo_nasce_sem_cargo_definido()
    {
        var usuario = new Usuario("Joao", "joao@email.com", "hash-da-senha");

        Assert.Null(usuario.Cargo);
    }

    [Fact]
    public void Usuario_novo_nao_e_admin()
    {
        var usuario = new Usuario("Joao", "joao@email.com", "hash-da-senha");

        Assert.False(usuario.EhAdmin);
    }

    [Fact]
    public void Usuario_novo_recebe_um_id()
    {
        var usuario = new Usuario("Joao", "joao@email.com", "hash-da-senha");

        Assert.NotEqual(Guid.Empty, usuario.Id);
    }

    [Fact]
    public void Dois_usuarios_novos_tem_ids_diferentes()
    {
        var primeiro = new Usuario("Joao", "joao@email.com", "hash-da-senha");
        var segundo = new Usuario("Ana", "ana@email.com", "hash-da-senha");

        Assert.NotEqual(primeiro.Id, segundo.Id);
    }

    [Fact]
    public void Nome_tem_os_espacos_das_pontas_removidos()
    {
        var usuario = new Usuario("  Joao  ", "joao@email.com", "hash-da-senha");

        Assert.Equal("Joao", usuario.Nome);
    }

    [Fact]
    public void Email_e_guardado_em_minusculas_e_sem_espacos_nas_pontas()
    {
        var usuario = new Usuario("Joao", "  Joao@Email.COM  ", "hash-da-senha");

        Assert.Equal("joao@email.com", usuario.Email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Nome_vazio_ou_em_branco_e_recusado(string? nome)
    {
        Assert.Throws<ArgumentException>(
            () => new Usuario(nome!, "joao@email.com", "hash-da-senha"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Email_vazio_ou_em_branco_e_recusado(string? email)
    {
        Assert.Throws<ArgumentException>(
            () => new Usuario("Joao", email!, "hash-da-senha"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Senha_vazia_ou_em_branco_e_recusada(string? senhaHash)
    {
        Assert.Throws<ArgumentException>(
            () => new Usuario("Joao", "joao@email.com", senhaHash!));
    }
}