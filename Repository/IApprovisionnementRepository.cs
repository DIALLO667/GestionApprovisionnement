using GestionApprovisionnement.Entity;

namespace GestionApprovisionnement.Repository
{
    public interface IApprovisionnementRepository
    {
        void AddApprovisionnement(Approvisionnement approvisionnement);
        Approvisionnement GetApprovisionnementByReference(string reference);
        List<Approvisionnement> GetAllApprovisionnements();
    }
}
