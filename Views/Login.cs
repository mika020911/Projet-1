using MagasinVetementsApp.Controller;
using MagasinVetementsApp.Models;
using MagasinVetementsApp.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;
using MySql.Data.MySqlClient;


namespace MagasinVetementsApp.Views
{
    public partial class Login : Form
    {
        private AuthController controller = new AuthController();
        public Login()
        {
            InitializeComponent();
            panel1email.Paint += Panel1email_Paint;
            textEmail.BorderStyle = BorderStyle.None;
            textMdp.BorderStyle = BorderStyle.None;
            panel1pass.Paint += Panel1email_Paint;
            panel3.Paint += Panel3_Paint;
        }


        // design
        private void Panel1email_Paint(object sender, PaintEventArgs e)
        {
            int radius = 15; // adapte selon la taille du panel
            var panel = (Panel)sender;

            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);
            int diameter = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            panel.Region = new Region(path);
        }



        private void Panel3_Paint(object sender, PaintEventArgs e)
        {
            int radius = 80; // adapte selon la taille du panel
            var panel = (Panel)sender;

            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);
            int diameter = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            panel.Region = new Region(path);
        }



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide(); // cacher le formulaire login actuel
            Sign_up signUp = new Sign_up(); // créer le formulaire d'inscription
            signUp.Show(); // afficher le formulaire
          
        }

        private void Log_Click(object sender, EventArgs e)
        {

            string email = textEmail.Text.Trim();
            string mdp = textMdp.Text.Trim();


          
            AuthController controller = new AuthController();
            Utilisateur utilisateur = controller.Connexion(email, mdp);
            Session.UtilisateurConnecte = utilisateur; // ✅ Stocker dans la session

            if (utilisateur != null)
            {

                // Lancer MainForm avec les infos utilisateur
                Dashboard main = new Dashboard();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
