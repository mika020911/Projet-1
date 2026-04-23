namespace MagasinVetementsApp.Models
{
    public class Fournisseur
    {
        public int Id_Fournisseur { get; set; }
        public string Nom_Fournisseur { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
