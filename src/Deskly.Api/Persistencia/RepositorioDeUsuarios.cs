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

    // Garante que o banco nunca guarde dois usuários com o mesmo e-mail.
    // Seguro de repetir: se o índice já existe igual, o MongoDB não faz nada.
    public async Task CriarIndicesAsync()
    {
        var chaves = Builders<Usuario>.IndexKeys.Ascending(u => u.Email);
        var opcoes = new CreateIndexOptions { Unique = true, Name = "email_unico" };

        await _colecao.Indexes.CreateOneAsync(new CreateIndexModel<Usuario>(chaves, opcoes));
    }

    // Devolve true se gravou, e false se o e-mail já existe.
    public async Task<bool> InserirAsync(Usuario usuario)
    {
        try
        {
            await _colecao.InsertOneAsync(usuario);
            return true;
        }
        catch (MongoWriteException erro) when (erro.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();

        return await _colecao
            .Find(u => u.Email == emailNormalizado)
            .FirstOrDefaultAsync();
    }

    public async Task<Usuario?> BuscarPorIdAsync(Guid id)
    {
        return await _colecao
            .Find(u => u.Id == id)
            .FirstOrDefaultAsync();
    }
}