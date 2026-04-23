using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MagasinVetementsApp.Controllers
{
    public class CommandeController
    {
        public bool AjouterCommandeClient(Commande commande)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO commande 
                                (date_commande, id_client, id_produit, quantite, prix_achat, statut) 
                                VALUES (@date, @client, @produit, @quantite, @prix, @statut)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@date", commande.Date_Commande);
                    cmd.Parameters.AddWithValue("@client", commande.Id_Client);
                    cmd.Parameters.AddWithValue("@produit", commande.Id_Produit);
                    cmd.Parameters.AddWithValue("@quantite", commande.Quantite);
                    cmd.Parameters.AddWithValue("@prix", commande.Prix_Achat);
                    cmd.Parameters.AddWithValue("@statut", commande.Statut);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool AjouterCommandeFournisseurAvecProduitTemporaire(Commande commande, Produit produit)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Ajouter le produit temporaire
                        string insertProduit = @"INSERT INTO produit 
                                        (nom, description, taille, couleur, prix_unitaire, stock, categorie, id_fournisseur) 
                                        VALUES (@nom, @desc, @taille, @couleur, @prix, @stock, @categorie, @fournisseur)";
                        using (var cmdProduit = new MySqlCommand(insertProduit, conn, transaction))
                        {
                            cmdProduit.Parameters.AddWithValue("@nom", produit.Nom);
                            cmdProduit.Parameters.AddWithValue("@desc", produit.Description);
                            cmdProduit.Parameters.AddWithValue("@taille", produit.Taille);
                            cmdProduit.Parameters.AddWithValue("@couleur", produit.Couleur);
                            cmdProduit.Parameters.AddWithValue("@prix", produit.Prix_Unitaire);
                            cmdProduit.Parameters.AddWithValue("@stock", produit.Stock);
                            cmdProduit.Parameters.AddWithValue("@categorie", produit.Categorie);
                            cmdProduit.Parameters.AddWithValue("@fournisseur", produit.Id_Fournisseur);
                            cmdProduit.ExecuteNonQuery();
                            produit.Id_Produit = (int)cmdProduit.LastInsertedId;
                        }


                        // Ajouter la commande avec l'ID du produit ajouté
                        string insertCommande = @"INSERT INTO commande 
                                                 (date_commande, id_fournisseur, id_produit, quantite, prix_achat, statut)
                                                 VALUES (@date, @fournisseur, @produit, @quantite, @prix, @statut)";
                        using (var cmdCommande = new MySqlCommand(insertCommande, conn, transaction))
                        {
                            cmdCommande.Parameters.AddWithValue("@date", commande.Date_Commande);
                            cmdCommande.Parameters.AddWithValue("@fournisseur", commande.Id_Fournisseur);
                            cmdCommande.Parameters.AddWithValue("@produit", produit.Id_Produit);
                            cmdCommande.Parameters.AddWithValue("@quantite", commande.Quantite);
                            cmdCommande.Parameters.AddWithValue("@prix", commande.Prix_Achat);
                            cmdCommande.Parameters.AddWithValue("@statut", commande.Statut);
                            cmdCommande.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public List<Commande> GetCommandesFournisseurs()
        {
            var liste = new List<Commande>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM commande WHERE id_fournisseur IS NOT NULL";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var commande = new Commande
                        {
                            Id_Commande = reader.GetInt32("id_commande"),
                            Id_Produit = reader.GetInt32("id_produit"),
                            Id_Fournisseur = reader.IsDBNull(reader.GetOrdinal("id_fournisseur")) ? null : (int?)reader.GetInt32("id_fournisseur"),
                            Quantite = reader.GetInt32("quantite"),
                            Prix_Achat = reader.GetDecimal("prix_achat"),
                            Date_Commande = reader.GetDateTime("date_commande"),
                            Statut = reader.GetString("statut")
                        };
                        liste.Add(commande);
                    }
                }
            }
            return liste;
        }

        public bool MarquerCommandeRecu(int idCommande)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Marquer la commande comme reçue
                        string updateCommande = "UPDATE commande SET statut = 'reçu' WHERE id_commande = @id";
                        using (var cmd = new MySqlCommand(updateCommande, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", idCommande);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Récupérer l'ID du produit concerné
                        string getProduitId = "SELECT id_produit FROM commande WHERE id_commande = @id";
                        int idProduit;
                        using (var cmd = new MySqlCommand(getProduitId, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", idCommande);
                            idProduit = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Mettre à jour le stock du produit
                        string updateStock = "UPDATE produit SET stock = stock + (SELECT quantite FROM commande WHERE id_commande = @id) WHERE id_produit = @idProduit";
                        using (var cmd = new MySqlCommand(updateStock, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", idCommande);
                            cmd.Parameters.AddWithValue("@idProduit", idProduit);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool SupprimerCommande(int idCommande)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM commande WHERE id_commande = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idCommande);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ConvertirCommandeEnVente(Commande commande)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO vente (date_vente, id_client, id_produit, quantite, prix_vente)
                                 VALUES (@date, @client, @produit, @quantite, @prix)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@date", commande.Date_Commande);
                    cmd.Parameters.AddWithValue("@client", commande.Id_Client);
                    cmd.Parameters.AddWithValue("@produit", commande.Id_Produit);
                    cmd.Parameters.AddWithValue("@quantite", commande.Quantite);
                    cmd.Parameters.AddWithValue("@prix", commande.Prix_Achat);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
