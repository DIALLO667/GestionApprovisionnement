using GestionApprovisionnement.Entity;

namespace GestionApprovisionnement.Service
{
    public interface IApprovisionnementService
    {
        void CreateApprovisionnement(Approvisionnement approvisionnement);
        Approvisionnement FindApprovisionnementByReference(string reference);
        List<Approvisionnement> ListAllApprovisionnements();
    }
}
