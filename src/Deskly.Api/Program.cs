using Deskly.Api.Persistencia;
using Deskly.Api.Seguranca;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Scalar.AspNetCore;

BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
MapeamentoDeUsuario.Registrar();
MapeamentoDeChamado.Registrar();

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
builder.Services.AddSingleton<RepositorioDeChamados>();

// Uma chave só, obtida uma vez: a mesma assina e confere o token
var chaveDeAssinatura = ChaveDeAssinatura.Obter(builder.Configuration, builder.Environment);
builder.Services.AddSingleton(chaveDeAssinatura);
builder.Services.AddSingleton<GeradorDeToken>();

// Como conferir o token que chega nas requisições
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        // Mantém o nome "sub" como está no token
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = chaveDeAssinatura,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            // O token não traz emissor nem público: é a mesma API que emite e confere
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

var app = builder.Build();

await app.Services.GetRequiredService<RepositorioDeUsuarios>().CriarIndicesAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();