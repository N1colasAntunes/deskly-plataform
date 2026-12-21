using System.Text;
using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class PoliticaDeSenhaTests
{
    [Theory]
    [InlineData("12345678")]
    [InlineData("uma senha com espaços")]
    [InlineData("açaí123!")]
    [InlineData("  abcd  ")]
    public void Aceita_senha_valida(string senha)
    {
        Assert.Null(PoliticaDeSenha.Validar(senha));
    }

    [Fact]
    public void Aceita_senha_com_64_caracteres()
    {
        var senha = new string('a', 64);

        Assert.Null(PoliticaDeSenha.Validar(senha));
    }

    [Fact]
    public void Aceita_senha_com_exatamente_72_bytes()
    {
        var senha = new string('ç', 36);

        Assert.Equal(72, Encoding.UTF8.GetByteCount(senha));
        Assert.Null(PoliticaDeSenha.Validar(senha));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("        ")]
    public void Recusa_senha_em_branco(string? senha)
    {
        Assert.Equal("A senha é obrigatória.", PoliticaDeSenha.Validar(senha));
    }

    [Fact]
    public void Recusa_senha_com_7_caracteres()
    {
        var mensagem = PoliticaDeSenha.Validar("1234567");

        Assert.Equal("A senha deve ter no mínimo 8 caracteres.", mensagem);
    }

    [Fact]
    public void Recusa_senha_com_65_caracteres()
    {
        var senha = new string('a', 65);

        var mensagem = PoliticaDeSenha.Validar(senha);

        Assert.Equal("A senha deve ter no máximo 64 caracteres.", mensagem);
    }

    [Fact]
    public void Recusa_senha_que_passa_de_72_bytes_mesmo_dentro_do_limite_de_caracteres()
    {
        var senha = new string('ç', 40);

        var mensagem = PoliticaDeSenha.Validar(senha);

        Assert.Equal(80, Encoding.UTF8.GetByteCount(senha));
        Assert.NotNull(mensagem);
        Assert.Contains("72 bytes", mensagem);
    }
}