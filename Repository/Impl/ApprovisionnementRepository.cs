using GestionApprovisionnement.Entity;

namespace GestionApprovisionnement.Repository.Impl
{
    public class ApprovisionnementRepository : IApprovisionnementRepository
    {
        private List<Approvisionnement> approvisionnements = new List<Approvisionnement>();

        public void AddApprovisionnement(Approvisionnement approvisionnement)
        {
            approvisionnements.Add(approvisionnement);
        }

        public Approvisionnement? GetApprovisionnementByReference(string reference)
        {
            foreach (var appro in approvisionnements)
            {
                if (appro.Reference == reference)
                {
                    return appro;
                }
            }
            return null;
        }

        public List<Approvisionnement> GetAllApprovisionnements()
        {
            return approvisionnements;
        }
    }
}
