namespace GestionApprovisionnement.Entity
{
    public class Approvisionnement
    {
        private static int count = 1;
        public string Reference { get; set; }
        public DateTime DateApprovisionnement { get; set; }
        public Fournisseur Fournisseur { get; set; }
        public string Article { get; set; }
        public int Quantite { get; set; }
        public double PrixUnitaire { get; set; }
        public double MontantTotal { get; set; }

        public Approvisionnement()
        {
            Reference = $"APP-2023-{count++:D3}";
            DateApprovisionnement = DateTime.Now;
            Fournisseur = new Fournisseur();
            Article = "";
            Quantite = 0;
            PrixUnitaire = 0;
            MontantTotal = 0;
        }

        public Approvisionnement(DateTime date, Fournisseur fournisseur, string article, int quantite, double prixUnitaire)
        {
            Reference = $"APP-2023-{count++:D3}";
            DateApprovisionnement = date;
            Fournisseur = fournisseur;
            Article = article;
            Quantite = quantite;
            PrixUnitaire = prixUnitaire;
            CalculerMontantTotal();
        }

        public void CalculerMontantTotal()
        {
            MontantTotal = Quantite * PrixUnitaire;
        }

        public override string ToString()
        {
            return $"Approvisionnement [ref={Reference}, date={DateApprovisionnement.ToString("dd/MM/yyyy")}, " +
                   $"fournisseur={Fournisseur.Nom}, article={Article}, qte={Quantite}, " +
                   $"PU={PrixUnitaire} FCFA, montant={MontantTotal} FCFA]";
        }
    }
}
