using Deskly.Core.Entidades;
using MongoDB.Driver;

namespace Deskly.Api.Persistencia;

public class RepositorioDeUsuarios
{
    private readonly IMongoCollection<Usuario> _colecao;

    public RepositorioDeUsuarios(IMongoDatabase banco)
    {
        _colecao = banco.GetCollection<Usuario>("usuarios");
    }

    public async Task InserirAsync(Usuario usuario)
    {
        await _colecao.InsertOneAsync(usuario);
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();

        return await _colecao
            .Find(u => u.Email == emailNormalizado)
            .FirstOrDefaultAsync();
    }
}