using Deskly.Core.Enums;

namespace Deskly.Core.Regras;

public static class HierarquiaDeCargos
{
    //se um bloco de cargo é maior que o outro (referencia: 0,1,2,3)  aí ele confirma
    //que o cargo é maior, porem o ? indica que o cargo pode ser nulo
    public static bool EhMaiorQue(Cargo? candidato, Cargo? referencia)
    {
        if (candidato is null || referencia is null)
            return false;

        return candidato.Value > referencia.Value;
    }
}