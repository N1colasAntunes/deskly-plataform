using Deskly.Api.Persistencia;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Scalar.AspNetCore;

BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
MapeamentoDeUsuario.Registrar();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var stringDeConexao = builder.Configuration["MongoDb:ConnectionString"]
    ?? throw new InvalidOperationException("Falta a configuração MongoDb:ConnectionString.");
var nomeDoBanco = builder.Configuration["MongoDb:NomeDoBanco"]
    ?? throw new InvalidOperationException("Falta a configuração MongoDb:NomeDoBanco.");

builder.Services.AddSingleton<IMongoClient>(new MongoClient(stringDeConexao));
builder.Services.AddSingleton(provedor =>
    provedor.GetRequiredService<IMongoClient>().GetDatabase(nomeDoBanco));
builder.Services.AddSingleton<RepositorioDeUsuarios>();

var app = builder.Build();

await app.Services.GetRequiredService<RepositorioDeUsuarios>().CriarIndicesAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();