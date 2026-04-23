namespace MagasinVetementsApp.Models
{
    public class Vente
    {
        public int Id_Vente { get; set; }
        public System.DateTime Date_Vente { get; set; }
        public int? Id_Client { get; set; }
        public int Id_Produit { get; set; }
        public int Quantite { get; set; }
        public decimal Prix_Vente { get; set; }

        // Pour les jointures
        public string NomClient { get; set; }
        public string NomProduit { get; set; }
    }
}