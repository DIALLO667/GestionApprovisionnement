using GestionApprovisionnement.Entity;
using GestionApprovisionnement.Repository;

namespace GestionApprovisionnement.Service.Impl
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private IApprovisionnementRepository approRepository;

        public ApprovisionnementService(IApprovisionnementRepository repository)
        {
            approRepository = repository;
        }

        public void CreateApprovisionnement(Approvisionnement approvisionnement)
        {
            approRepository.AddApprovisionnement(approvisionnement);
        }

        public Approvisionnement FindApprovisionnementByReference(string reference)
        {
            return approRepository.GetApprovisionnementByReference(reference);
        }

        public List<Approvisionnement> ListAllApprovisionnements()
        {
            return approRepository.GetAllApprovisionnements();
        }
    }
}
