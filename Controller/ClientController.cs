using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MagasinVetementsApp.Controllers
{
    public class ClientController
    {
        public List<Client> GetAll()
        {
            var clients = new List<Client>();

            try
            {
                using (var conn = DataBase.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM client ORDER BY nom, prenom";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new Client
                            {
                                Id_Client = reader.GetInt32("id_client"),
                                Nom = reader.GetString("nom"),
                                Prenom = reader.GetString("prenom"),
                                Telephone = reader.GetString("telephone"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la récupération des clients: " + ex.Message);
            }

            return clients;
        }

        public bool AjouterClient(Client client)
        {
            if (ClientExisteDeja(client))
            {
                throw new Exception("Un client avec le même nom, prénom et téléphone existe déjà.");
            }

            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO client (nom, prenom, telephone, email) VALUES (@nom, @prenom, @tel, @email)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", client.Nom);
                    cmd.Parameters.AddWithValue("@prenom", client.Prenom);
                    cmd.Parameters.AddWithValue("@tel", client.Telephone);
                    cmd.Parameters.AddWithValue("@email", client.Email ?? (object)DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ModifierClient(Client client)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE client SET 
                        nom = @nom, 
                        prenom = @prenom, 
                        telephone = @tel,
                        email = @email
                        WHERE id_client = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", client.Nom);
                    cmd.Parameters.AddWithValue("@prenom", client.Prenom);
                    cmd.Parameters.AddWithValue("@tel", client.Telephone);
                    cmd.Parameters.AddWithValue("@email", client.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", client.Id_Client);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SupprimerClient(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM client WHERE id_client = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Client GetById(int id)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM client WHERE id_client = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                Id_Client = reader.GetInt32("id_client"),
                                Nom = reader.GetString("nom"),
                                Prenom = reader.GetString("prenom"),
                                Telephone = reader.GetString("telephone"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email")
                            };
                        }
                    }
                }
            }
            return null;
        }

        private bool ClientExisteDeja(Client client)
        {
            using (var conn = DataBase.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM client WHERE nom = @nom AND prenom = @prenom AND telephone = @tel";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", client.Nom);
                    cmd.Parameters.AddWithValue("@prenom", client.Prenom);
                    cmd.Parameters.AddWithValue("@tel", client.Telephone);

                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}