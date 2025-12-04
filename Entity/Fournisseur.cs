namespace GestionApprovisionnement.Entity
{
    public class Fournisseur
    {
        private static int count = 1;
        public int Id { get; set; }
        public string Nom { get; set; }

        public Fournisseur()
        {
            Id = count++;
            Nom = "Inconnu";
        }

        public Fournisseur(string nom)
        {
            Id = count++;
            Nom = nom;
        }

        public override string ToString()
        {
            return $"Fournisseur [id={Id}, nom={Nom}]";
        }
    }
}
