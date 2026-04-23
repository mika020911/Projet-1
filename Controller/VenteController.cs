using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;

namespace MagasinVetementsApp.Controllers
{
    public class VenteController
    {

        public bool AjouterVente(Vente vente)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
            INSERT INTO vente (date_vente, id_client, id_produit, quantite, prix_vente)
            VALUES (@date, @client, @produit, @quantite, @prix)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@date", vente.Date_Vente);
                    cmd.Parameters.AddWithValue("@client", vente.Id_Client);
                    cmd.Parameters.AddWithValue("@produit", vente.Id_Produit);
                    cmd.Parameters.AddWithValue("@quantite", vente.Quantite);
                    cmd.Parameters.AddWithValue("@prix", vente.Prix_Vente);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public List<Vente> GetAllVentesAvecDetails()
        {

            var ventes = new List<Vente>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT v.id_vente, v.date_vente, v.id_client, c.nom as nom_client, 
                           v.id_produit, p.nom as nom_produit, v.quantite, v.prix_vente
                    FROM vente v
                    LEFT JOIN client c ON v.id_client = c.id_client
                    JOIN produit p ON v.id_produit = p.id_produit";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    int indexIdClient = reader.GetOrdinal("id_client");
                    int indexNomClient = reader.GetOrdinal("nom_client");
                    while (reader.Read())
                    {
                        ventes.Add(new Vente
                        {

                            Id_Vente = reader.GetInt32("id_vente"),
                            Date_Vente = reader.GetDateTime("date_vente"),
                            Id_Client = reader.IsDBNull(indexIdClient) ? (int?)null : reader.GetInt32(indexIdClient),
                            NomClient = reader.IsDBNull(indexNomClient) ? string.Empty : reader.GetString(indexNomClient),
                            Id_Produit = reader.GetInt32("id_produit"),
                            NomProduit = reader.GetString("nom_produit"),
                            Quantite = reader.GetInt32("quantite"),
                            Prix_Vente = reader.GetDecimal("prix_vente")
                        });
                    }
                }
            }
            return ventes;
        }

        public List<Vente> GetVentesParClient(int idClient)
        {
            var ventes = new List<Vente>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
                SELECT v.id_vente, v.date_vente, p.nom as nom_produit, 
                       v.quantite, v.prix_vente
                FROM vente v
                JOIN produit p ON v.id_produit = p.id_produit
                WHERE v.id_client = @idClient
                ORDER BY v.date_vente DESC"; // Tri par date

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idClient", idClient);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ventes.Add(new Vente
                            {
                                Id_Vente = reader.GetInt32("id_vente"),
                                Date_Vente = reader.GetDateTime("date_vente"),
                                NomProduit = reader.GetString("nom_produit"),
                                Quantite = reader.GetInt32("quantite"),
                                Prix_Vente = reader.GetDecimal("prix_vente")
                            });
                        }
                    }
                }
            }
            return ventes;
        }
        public Vente GetVenteOriginale(int idVente)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM vente WHERE id_vente = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idVente);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Vente
                            {
                                Id_Vente = reader.GetInt32("id_vente"),
                                Quantite = reader.GetInt32("quantite"),
                                Id_Produit = reader.GetInt32("id_produit")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool ModifierVente(Vente vente)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
            UPDATE vente 
            SET quantite = @quantite, 
                prix_vente = @prix
            WHERE id_vente = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@quantite", vente.Quantite);
                    cmd.Parameters.AddWithValue("@prix", vente.Prix_Vente);
                    cmd.Parameters.AddWithValue("@id", vente.Id_Vente);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SupprimerVente(int idVente)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM vente WHERE id_vente = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idVente);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Vente GetById(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM vente WHERE id_vente = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int colIdClient = reader.GetOrdinal("id_client");
                            return new Vente
                            {
                                Id_Vente = reader.GetInt32("id_vente"),
                                Date_Vente = reader.GetDateTime("date_vente"),
                                Id_Client = reader.IsDBNull(colIdClient) ? (int?)null : reader.GetInt32(colIdClient),
                                Id_Produit = reader.GetInt32("id_produit"),
                                Quantite = reader.GetInt32("quantite"),
                                Prix_Vente = reader.GetDecimal("prix_vente")
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}