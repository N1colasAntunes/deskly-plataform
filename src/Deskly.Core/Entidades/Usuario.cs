using System.Runtime.CompilerServices;
using Deskly.Core.Enums;

// Só o projeto de testes enxerga os membros internal do Core
[assembly: InternalsVisibleTo("Deskly.Core.Tests")]

namespace Deskly.Core.Entidades;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string SenhaHash { get; private set; }
    public Cargo? Cargo { get; private set; }
    public bool EhAdmin { get; private set; }

    // Usado só por quem reconstrói o usuário a partir do banco (o driver, por reflexão).
    // É privado: nenhum código consegue criar um Usuario sem passar pela validação abaixo.
    private Usuario()
    {
        Nome = null!;
        Email = null!;
        SenhaHash = null!;
    }

    public Usuario(string nome, string email, string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.", nameof(nome));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O e-mail é obrigatório.", nameof(email));

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ArgumentException("A senha é obrigatória.", nameof(senhaHash));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        SenhaHash = senhaHash;
        Cargo = null;
        EhAdmin = false;
    }

    // Só para os testes: em produção, o primeiro admin é marcado direto no banco
    internal static Usuario CriarAdmin(string nome, string email, string senhaHash)
    {
        var admin = new Usuario(nome, email, senhaHash);
        admin.EhAdmin = true;
        return admin;
    }

    public bool PodeDefinirCargos()
    {
        return EhAdmin || Cargo >= Enums.Cargo.Senior;
    }

    public void DefinirCargo(Usuario quemDefine, Cargo novoCargo)
    {
        ArgumentNullException.ThrowIfNull(quemDefine);

        if (!quemDefine.PodeDefinirCargos())
            throw new InvalidOperationException("Só sênior, alto escalão e admin podem definir cargos.");

        if (!Enum.IsDefined(novoCargo))
            throw new ArgumentOutOfRangeException(nameof(novoCargo), "O cargo é inválido.");

        Cargo = novoCargo;
    }
}