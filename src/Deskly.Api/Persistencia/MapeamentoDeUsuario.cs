using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Deskly.Api.Persistencia;

public static class MapeamentoDeUsuario
{
    public static void Registrar()
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(Usuario)))
            return;

        BsonClassMap.RegisterClassMap<Usuario>(mapa =>
        {
            mapa.AutoMap();

            mapa.GetMemberMap(u => u.Cargo)
                .SetSerializer(new NullableSerializer<Cargo>(new EnumSerializer<Cargo>(BsonType.String)));
        });
    }
}