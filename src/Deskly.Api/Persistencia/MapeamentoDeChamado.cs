using Deskly.Core.Entidades;
using Deskly.Core.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Deskly.Api.Persistencia;

public static class MapeamentoDeChamado
{
    public static void Registrar()
    {
        if (BsonClassMap.IsClassMapRegistered(typeof(Chamado)))
            return;

        BsonClassMap.RegisterClassMap<Chamado>(mapa =>
        {
            mapa.AutoMap();

            mapa.GetMemberMap(c => c.Prioridade)
                .SetSerializer(new EnumSerializer<Prioridade>(BsonType.String));

            mapa.GetMemberMap(c => c.Impacto)
                .SetSerializer(new NullableSerializer<Impacto>(new EnumSerializer<Impacto>(BsonType.String)));

            mapa.GetMemberMap(c => c.Estado)
                .SetSerializer(new EnumSerializer<EstadoChamado>(BsonType.String));

            mapa.GetMemberMap(c => c.CargoDeQuemAbriu)
                .SetSerializer(new EnumSerializer<Cargo>(BsonType.String));
        });
    }
}