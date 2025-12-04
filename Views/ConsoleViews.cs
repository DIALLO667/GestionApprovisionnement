using GestionApprovisionnement.Entity;
using GestionApprovisionnement.Service;

namespace GestionApprovisionnement.Views
{
    public class ConsoleViews
    {
        private IApprovisionnementService approService;
        private List<Fournisseur> fournisseurs;

        public ConsoleViews(IApprovisionnementService service)
        {
            approService = service;
            fournisseurs = new List<Fournisseur>();
            InitialiserFournisseurs();
        }

        private void InitialiserFournisseurs()
        {
            // Données simulées
            fournisseurs.Add(new Fournisseur("Textiles Dakar SARL"));
            fournisseurs.Add(new Fournisseur("Mercerie Centrale"));
            fournisseurs.Add(new Fournisseur("Tissus Premium"));
        }

        public void Run()
        {
            bool continuer = true;
            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        CreerApprovisionnement();
                        break;
                    case "2":
                        ListerApprovisionnements();
                        break;
                    case "3":
                        Console.WriteLine("\nAu revoir!");
                        continuer = false;
                        break;
                    default:
                        Console.WriteLine("\nOption invalide. Veuillez réessayer.");
                        break;
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        private void AfficherMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("   GESTION DES APPROVISIONNEMENTS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Créer un approvisionnement");
            Console.WriteLine("2. Lister les approvisionnements");
            Console.WriteLine("3. Quitter");
            Console.WriteLine("========================================");
            Console.Write("Choisissez une option: ");
        }

        private void CreerApprovisionnement()
        {
            Console.Clear();
            Console.WriteLine("=== NOUVEL APPROVISIONNEMENT ===\n");

            // Sélection du fournisseur
            Console.WriteLine("Fournisseurs disponibles:");
            for (int i = 0; i < fournisseurs.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {fournisseurs[i].Nom}");
            }
            Console.Write("Choisissez un fournisseur (numéro): ");
            int choixFournisseur = int.Parse(Console.ReadLine()) - 1;
            Fournisseur fournisseur = fournisseurs[choixFournisseur];

            // Date
            Console.Write("Date (jj/mm/aaaa) ou Entrée pour aujourd'hui: ");
            string dateStr = Console.ReadLine();
            DateTime date = string.IsNullOrWhiteSpace(dateStr) ? DateTime.Now : DateTime.Parse(dateStr);

            // Article
            Console.Write("Article: ");
            string article = Console.ReadLine();

            // Quantité
            Console.Write("Quantité: ");
            int quantite = int.Parse(Console.ReadLine());

            // Prix unitaire
            Console.Write("Prix unitaire (FCFA): ");
            double prixUnitaire = double.Parse(Console.ReadLine());

            // Créer l'approvisionnement
            Approvisionnement appro = new Approvisionnement(date, fournisseur, article, quantite, prixUnitaire);

            // Enregistrer
            approService.CreateApprovisionnement(appro);
            
            Console.WriteLine($"\n✓ Approvisionnement '{appro.Reference}' créé avec succès!");
            Console.WriteLine($"  Montant total: {appro.MontantTotal} FCFA");
        }

        private void ListerApprovisionnements()
        {
            Console.Clear();
            Console.WriteLine("=== LISTE DES APPROVISIONNEMENTS ===\n");

            List<Approvisionnement> appros = approService.ListAllApprovisionnements();

            if (appros.Count == 0)
            {
                Console.WriteLine("Aucun approvisionnement trouvé.");
                return;
            }

            Console.WriteLine($"{"Référence",-15} {"Date",-12} {"Fournisseur",-25} {"Article",-20} {"Qté",-8} {"PU",-12} {"Montant",-15}");
            Console.WriteLine(new string('-', 110));

            foreach (var appro in appros)
            {
                Console.WriteLine($"{appro.Reference,-15} " +
                                $"{appro.DateApprovisionnement.ToString("dd/MM/yyyy"),-12} " +
                                $"{appro.Fournisseur.Nom,-25} " +
                                $"{appro.Article,-20} " +
                                $"{appro.Quantite,-8} " +
                                $"{appro.PrixUnitaire + " FCFA",-12} " +
                                $"{appro.MontantTotal + " FCFA",-15}");
            }

            Console.WriteLine(new string('-', 110));
            Console.WriteLine($"Total: {appros.Count} approvisionnement(s)");
        }
    }
}
