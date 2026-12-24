using Deskly.Core.Entidades;
using MongoDB.Driver;

namespace Deskly.Api.Persistencia;

public class RepositorioDeChamados
{
    private readonly IMongoCollection<Chamado> _chamados;

    public RepositorioDeChamados(IMongoDatabase banco)
    {
        _chamados = banco.GetCollection<Chamado>("chamados");
    }

    public async Task InserirAsync(Chamado chamado)
    {
        await _chamados.InsertOneAsync(chamado);
    }

    public async Task<List<Chamado>> ListarPorSolicitanteAsync(Guid solicitanteId)
    {
        return await _chamados
            .Find(c => c.AbertoPorId == solicitanteId)
            .SortByDescending(c => c.AbertoEm)
            .ToListAsync();
    }

    public async Task<Chamado?> BuscarPorIdAsync(Guid id)
    {
        return await _chamados
            .Find(c => c.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task AtualizarAsync(Chamado chamado)
    {
        await _chamados.ReplaceOneAsync(c => c.Id == chamado.Id, chamado);
    }
}