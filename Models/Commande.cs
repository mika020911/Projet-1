using System;

namespace MagasinVetementsApp.Models
{
    public class Commande
    {
        public int Id_Commande { get; set; }
        public DateTime Date_Commande { get; set; }

        // Ajouter cette propriété
        public int? Id_Client { get; set; }  // nullable car une commande peut être client ou fournisseur

        public int? Id_Fournisseur { get; set; } // nullable aussi

        public int Id_Produit { get; set; }
        public int Quantite { get; set; }
        public decimal Prix_Achat { get; set; }
        public string Statut { get; set; } = "en attente";
    }
}
