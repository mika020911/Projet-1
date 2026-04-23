using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MagasinVetementsApp.Controllers
{
    public class FournisseurController
    {
        public bool AjouterFournisseur(Fournisseur fournisseur)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO fournisseur (nom_fournisseur, adresse, telephone, email) " +
                               "VALUES (@nom, @adresse, @tel, @email)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", fournisseur.Nom_Fournisseur);
                    cmd.Parameters.AddWithValue("@adresse", fournisseur.Adresse);
                    cmd.Parameters.AddWithValue("@tel", fournisseur.Telephone);
                    cmd.Parameters.AddWithValue("@email", fournisseur.Email ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Fournisseur GetById(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM fournisseur WHERE id_fournisseur = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Fournisseur
                            {
                                Id_Fournisseur = reader.GetInt32("id_fournisseur"),
                                Nom_Fournisseur = reader.GetString("nom_fournisseur"),
                                Adresse = reader.GetString("adresse"),
                                Telephone = reader.GetString("telephone"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Fournisseur> GetAll()
        {
            var liste = new List<Fournisseur>();
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM fournisseur";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new Fournisseur
                        {
                            Id_Fournisseur = reader.GetInt32("id_fournisseur"),
                            Nom_Fournisseur = reader.GetString("nom_fournisseur"),
                            Adresse = reader.GetString("adresse"),
                            Telephone = reader.GetString("telephone"),
                            Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email")
                        });
                    }
                }
            }
            return liste;
        }

        public bool ModifierFournisseur(Fournisseur fournisseur)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE fournisseur SET 
                        nom_fournisseur = @nom, 
                        adresse = @adresse, 
                        telephone = @tel, 
                        email = @email
                        WHERE id_fournisseur = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", fournisseur.Nom_Fournisseur);
                    cmd.Parameters.AddWithValue("@adresse", fournisseur.Adresse);
                    cmd.Parameters.AddWithValue("@tel", fournisseur.Telephone);
                   
                    cmd.Parameters.AddWithValue("@id", fournisseur.Id_Fournisseur);
                    cmd.Parameters.AddWithValue("@email", fournisseur.Email ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SupprimerFournisseur(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM fournisseur WHERE id_fournisseur = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
