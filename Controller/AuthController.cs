using MagasinVetementsApp.config;
using MagasinVetementsApp.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MagasinVetementsApp.Controller
{
   public class AuthController
    {


        public Utilisateur Connexion(string email, string motDePasse)
        {
            Utilisateur utilisateur = null;

            using (MySqlConnection db = DataBase.GetConnection())
            {
                db.Open();
                string query = "SELECT nom, prenom, email  FROM utilisateur WHERE email = @email AND mot_de_passe = @motDePasse";
                MySqlCommand cmd = new MySqlCommand(query, db);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@motDePasse", motDePasse); // 🔐 stocké en clair ou hashé ?

                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    utilisateur = new Utilisateur
                   {
                        Nom = reader["nom"].ToString(),
                        Prenom = reader["prenom"].ToString(),
                        Email = reader["email"].ToString(),
                        
                    };
                }
            }

            return utilisateur;
        }


        public bool Login(string email, string motDePasse)
        {

       



            try
            {
                using (MySqlConnection db = DataBase.GetConnection())
                {
                    db.Open();
                    string query = "SELECT COUNT(*) FROM utilisateur WHERE email=@email AND mot_de_passe=@mdp";
                    MySqlCommand cmd = new MySqlCommand(query, db);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@mdp", motDePasse);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de login : " + ex.Message);
                return false;
            }
            finally
            {
                using (MySqlConnection db = DataBase.GetConnection())
                {
                    db.Close();
                }
            }
        
        }

        public bool SignUp(Utilisateur user)
        {
            try
            {
                using (MySqlConnection db = DataBase.GetConnection())
                {
                    db.Open();
                    string query = "INSERT INTO utilisateur (email, mot_de_passe,nom,prenom,telephone) VALUES (@email, @mdp, @nom, @prenom, @telephone)";
                    MySqlCommand cmd = new MySqlCommand(query, db);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@mdp", user.MotDePasse);
                    cmd.Parameters.AddWithValue("@nom", user.Nom);
                    cmd.Parameters.AddWithValue("@prenom", user.Prenom);
                    cmd.Parameters.AddWithValue("@telephone", user.Tel);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'inscription : " + ex.Message);
                return false;
            }
            finally
            {
                using (MySqlConnection db = DataBase.GetConnection())
                {
                    db.Close();
                 }
                    
            }
        }
    }
}
