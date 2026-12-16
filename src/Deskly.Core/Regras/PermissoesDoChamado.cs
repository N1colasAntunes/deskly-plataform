using Deskly.Core.Enums;

namespace Deskly.Core.Regras;

public static class PermissoesDoChamado
{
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

        return HierarquiaDeCargos.EhMaiorQue(cargoDeQuemAssume, cargoDeQuemAbriu);
    }
}