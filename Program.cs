using GestionApprovisionnement.Repository;
using GestionApprovisionnement.Repository.Impl;
using GestionApprovisionnement.Service;
using GestionApprovisionnement.Service.Impl;
using GestionApprovisionnement.Views;

IApprovisionnementRepository repository = new ApprovisionnementRepository();
IApprovisionnementService service = new ApprovisionnementService(repository);

ConsoleViews view = new ConsoleViews(service);
view.Run();
