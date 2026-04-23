namespace MagasinVetementsApp.Models
{
    public class Client
    {
        public int Id_Client { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; }
    }
}