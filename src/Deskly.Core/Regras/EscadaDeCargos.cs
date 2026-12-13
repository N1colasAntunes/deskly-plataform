using Deskly.Core.Enums;

namespace Deskly.Core.Regras;


public static class EscadaDeCargos
{
    //se um bloco de cargo é maior que o outro (referencia: 0,1,2,3)  aí ele confirma
    //que o cargo é maior, porem o ? indica que o cargo pode ser nulo
    public static bool EhMaiorQue(Cargo? candidato, Cargo? referencia)
    {
        if (candidato is null || referencia is null)
            return false;

        return candidato.Value > referencia.Value;
    }

    //verificações:
    //é admin
    //se abriu o próprio chamado
    //se o cargo de quem assume é maior que o cargo de quem abriu
    public static bool PodeAssumir(
    Cargo? cargoDeQuemAssume,
    bool ehAdmin,
    Cargo? cargoDeQuemAbriu,
    bool abriuOProprioChamado)
    {
        if (abriuOProprioChamado)
            return false;

        if (ehAdmin)
            return true;

        return EhMaiorQue(cargoDeQuemAssume, cargoDeQuemAbriu);
    }
}

