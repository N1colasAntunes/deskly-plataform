using Deskly.Core.Regras;
using Xunit;

namespace Deskly.Core.Tests.Regras;

public class FormatoDeEmailTests
{
    [Theory]
    [InlineData("ana@hotmail.com")]
    [InlineData("ana@empresa.com.br")]
    [InlineData("ana.silva@email.com")]
    [InlineData("ana+chamado@empresa.com")]
    [InlineData("ana@sub-dominio.empresa.com")]
    [InlineData("  ana@hotmail.com  ")]
    [InlineData("ANA@Hotmail.COM")]
    public void Aceita_email_com_formato_valido(string email)
    {
        Assert.True(FormatoDeEmail.EhValido(email));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Recusa_email_em_branco(string? email)
    {
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Theory]
    [InlineData("anahotmail.com")]
    [InlineData("ana@silva@hotmail.com")]
    public void Recusa_email_sem_exatamente_um_arroba(string email)
    {
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Theory]
    [InlineData("@hotmail.com")]
    [InlineData(".ana@hotmail.com")]
    [InlineData("ana.@hotmail.com")]
    [InlineData("ana..silva@hotmail.com")]
    [InlineData("an a@hotmail.com")]
    public void Recusa_email_com_parte_local_invalida(string email)
    {
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Theory]
    [InlineData("ana@")]
    [InlineData("ana@hotmail")]
    [InlineData("ana@hotmail..com")]
    [InlineData("ana@.hotmail.com")]
    [InlineData("ana@hotmail.com.")]
    [InlineData("ana@-hotmail.com")]
    [InlineData("ana@hot mail.com")]
    public void Recusa_email_com_dominio_invalido(string email)
    {
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Theory]
    [InlineData("ana@hotmail.c")]
    [InlineData("ana@hotmail.123")]
    public void Recusa_email_com_sufixo_invalido(string email)
    {
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Fact]
    public void Aceita_parte_local_com_64_caracteres()
    {
        var email = EmailComParteLocalDe(64);

        Assert.True(FormatoDeEmail.EhValido(email));
    }

    [Fact]
    public void Recusa_parte_local_com_65_caracteres()
    {
        var email = EmailComParteLocalDe(65);

        Assert.False(FormatoDeEmail.EhValido(email));
    }

    [Fact]
    public void Recusa_email_com_tamanho_total_acima_de_254_caracteres()
    {
        var email = EmailComTamanhoTotalAcimaDoLimite();

        Assert.True(email.Length > 254);
        Assert.False(FormatoDeEmail.EhValido(email));
    }

    private static string EmailComParteLocalDe(int tamanho)
    {
        return $"{new string('a', tamanho)}@hotmail.com";
    }

    private static string EmailComTamanhoTotalAcimaDoLimite()
    {
        var rotulo = new string('b', 50);
        var dominio = string.Join('.', rotulo, rotulo, rotulo, rotulo, "com");

        return $"{new string('a', 64)}@{dominio}";
    }
}