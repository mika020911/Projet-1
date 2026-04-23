namespace MagasinVetementsApp.Models
{
    public class Produit
    {
        public int Id_Produit { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Taille { get; set; } = string.Empty;
        public string Couleur { get; set; } = string.Empty;
        public decimal Prix_Unitaire { get; set; }
        public int Stock { get; set; }
        public string Categorie { get; set; } = string.Empty;
        public int Id_Fournisseur { get; set; }
    }
}
