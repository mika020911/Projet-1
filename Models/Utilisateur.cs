using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagasinVetementsApp.Models
{

    // Classe simple qui représente un utilisateur (POCO : Plain Old CLR Object).

    // Tu peux l’utiliser pour transporter les infos entre la View et le Controller.
    public class Utilisateur
    {


        public string Nom { get; set; }
        public string MotDePasse { get; set; }
        public string Email { get; set;}
        public string Tel { get; set;}
        public string Prenom { get; set;}

        public Utilisateur() { }

        public Utilisateur(string nom, string motDePasse, string email, string tel, string prenom)
        {
            Nom = nom;
            MotDePasse = motDePasse;
            Email = email;
            Tel = tel;
            Prenom = prenom;

        }
    }
}
