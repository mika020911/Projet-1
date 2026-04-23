using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MagasinVetementsApp.Controllers
{
    public class ProduitController
    {
        public bool AjouterProduit(Produit produit)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
                    INSERT INTO produit 
                    (nom, description, taille, couleur, prix_unitaire, stock,categorie, id_fournisseur) 
                    VALUES (@nom, @desc, @taille, @couleur, @prix, @stock,@categorie, @fournisseur);
                    SELECT LAST_INSERT_ID();";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", produit.Nom);
                    cmd.Parameters.AddWithValue("@desc", produit.Description);
                    cmd.Parameters.AddWithValue("@taille", produit.Taille);
                    cmd.Parameters.AddWithValue("@couleur", produit.Couleur);
                    cmd.Parameters.AddWithValue("@prix", produit.Prix_Unitaire);
                    cmd.Parameters.AddWithValue("@stock", produit.Stock);
                    cmd.Parameters.AddWithValue("@categorie", produit.Categorie);
                    cmd.Parameters.AddWithValue("@fournisseur", produit.Id_Fournisseur);

                    var result = cmd.ExecuteScalar();
                    produit.Id_Produit = Convert.ToInt32(result);
                    return produit.Id_Produit > 0;
                }
            }
        }

        public bool AjouterStock(int idProduit, int quantite)
        {
            using (var connection = DataBase.GetConnection())
            {
                connection.Open();
                string query = "UPDATE produit SET stock = stock + @quantite WHERE id_produit = @idProduit";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@quantite", quantite);
                    cmd.Parameters.AddWithValue("@idProduit", idProduit);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SupprimerProduit(int idProduit)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM produit WHERE id_produit = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idProduit);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Produit GetById(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM produit WHERE id_produit = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Produit
                            {
                                Id_Produit = reader.GetInt32("id_produit"),
                                Nom = reader.GetString("nom"),
                                Description = reader.GetString("description"),
                                Taille = reader.GetString("taille"),
                                Couleur = reader.GetString("couleur"),
                                Prix_Unitaire = reader.GetDecimal("prix_unitaire"),
                                Stock = reader.GetInt32("stock"),
                                Categorie = reader.GetString("categorie"),
                                Id_Fournisseur = reader.GetInt32("id_fournisseur")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Produit> GetAll()
        {
            var liste = new List<Produit>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM produit";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new Produit
                        {
                            Id_Produit = reader.GetInt32("id_produit"),
                            Nom = reader.GetString("nom"),
                            Description = reader.GetString("description"),
                            Taille = reader.GetString("taille"),
                            Couleur = reader.GetString("couleur"),
                            Prix_Unitaire = reader.GetDecimal("prix_unitaire"),
                            Stock = reader.GetInt32("stock"),
                            Categorie = reader.GetString("categorie"),
                            Id_Fournisseur = (int)(reader.IsDBNull(reader.GetOrdinal("id_fournisseur"))
                    ? (int?)null
                    : reader.GetInt32(reader.GetOrdinal("id_fournisseur")))
                        });
                    }
                }
            }
            return liste;
        }

        public bool ModifierProduit(Produit produitModifie)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
                    UPDATE produit SET
                        nom = @nom,
                        description = @desc,
                        taille = @taille,
                        couleur = @couleur,
                        prix_unitaire = @prix,
                        stock = @stock,
                        id_fournisseur = @fournisseur
                    WHERE id_produit = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", produitModifie.Nom);
                    cmd.Parameters.AddWithValue("@desc", produitModifie.Description);
                    cmd.Parameters.AddWithValue("@taille", produitModifie.Taille);
                    cmd.Parameters.AddWithValue("@couleur", produitModifie.Couleur);
                    cmd.Parameters.AddWithValue("@prix", produitModifie.Prix_Unitaire);
                    cmd.Parameters.AddWithValue("@stock", produitModifie.Stock);
                    cmd.Parameters.AddWithValue("@categorie", produitModifie.Categorie);
                    cmd.Parameters.AddWithValue("@fournisseur", produitModifie.Id_Fournisseur);
                    cmd.Parameters.AddWithValue("@id", produitModifie.Id_Produit);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool VerifierStockDisponible(int idProduit, int quantiteDemandee)
        {
            Produit produit = GetById(idProduit);
            return produit != null && produit.Stock >= quantiteDemandee;
        }

        public bool VerifierStockMinimum(int idProduit)
        {
            const int STOCK_MINIMUM = 5;
            Produit produit = GetById(idProduit);
            return produit != null && produit.Stock >= STOCK_MINIMUM;
        }

        public List<Produit> GetProduitsRecus()
        {
            var produitsRecus = new List<Produit>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT p.* 
                    FROM produit p
                    JOIN commande c ON p.id_produit = c.id_produit
                    WHERE c.id_client IS NULL AND c.statut = 'reçu'";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produitsRecus.Add(new Produit
                        {
                            Id_Produit = reader.GetInt32("id_produit"),
                            Nom = reader.GetString("nom"),
                            Description = reader.GetString("description"),
                            Taille = reader.GetString("taille"),
                            Couleur = reader.GetString("couleur"),
                            Prix_Unitaire = reader.GetDecimal("prix_unitaire"),
                            Stock = reader.GetInt32("stock"),
                            Categorie = reader.GetString("categorie"),
                            Id_Fournisseur = reader.GetInt32("id_fournisseur")
                        });
                    }
                }
            }
            return produitsRecus;
        }

        public bool AjusterStock(int idProduit, int delta)
        {
            using (var connection = DataBase.GetConnection())
            {
                connection.Open();
                string query = "UPDATE produit SET stock = stock + @delta WHERE id_produit = @idProduit";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@delta", delta);
                    cmd.Parameters.AddWithValue("@idProduit", idProduit);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}