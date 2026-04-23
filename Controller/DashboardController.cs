using MagasinVetementsApp.config;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagasinVetementsApp.Controller
{
    public class DashboardController
    {
        public int GetNombreProduits()
        {
            return ProduitDAO.Compter(); // Ex: SELECT COUNT(*) FROM produit
        }
        /*
                public decimal GetVentesDuMois()
                {
                    return VenteDAO.TotalVentesDuMois(); // Ex: SELECT SUM(total) WHERE mois en cours
                }

                public int GetNombreClients()
                {
                    return ClientDAO.Compter();
                }

        */
        public (decimal gain, decimal depense) GetStats()
        {
            decimal gain = VenteDAO.TotalVentes();
            decimal depense = CommandeDAO.TotalDepenses();
            return (gain, depense);
        }

    }

    public static class ProduitDAO
    {
        public static int Compter()
        {
            using (MySqlConnection conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT IFNULL(SUM(stock), 0) FROM produit";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
    public static class VenteDAO
    {
        public static decimal TotalVentes()
        {
            using (MySqlConnection conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT IFNULL(SUM(prix_vente * quantite), 0) FROM vente";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }
    }

    public static class CommandeDAO
    {
        public static decimal TotalDepenses()
        {
            using (MySqlConnection conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT IFNULL(SUM(prix_achat * quantite), 0) FROM commande";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }
    }



}
