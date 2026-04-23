using MagasinVetementsApp.Controller;
using MagasinVetementsApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace MagasinVetementsApp.Views
{
    public partial class Sign_up : Form
    {
        private AuthController controller = new AuthController();
        public Sign_up()
        {
            InitializeComponent();
            panel1email.Paint += Panel1email_Paint;
            textBox1.BorderStyle = BorderStyle.None;
            textBox2.BorderStyle = BorderStyle.None;
            textNom.BorderStyle = BorderStyle.None;
            TextPrenom.BorderStyle = BorderStyle.None;
            TextTel.BorderStyle = BorderStyle.None;
            panel1pass.Paint += Panel1email_Paint;
            panel3.Paint += Panel3_Paint;
            panel1.Paint += Panel1email_Paint;
            panel2.Paint += Panel1email_Paint;
            panel4.Paint += Panel1email_Paint;
        }
        // regex test

        private bool EstEmailValide(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        // sign button

        private void Sign_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string mdp = textBox2.Text.Trim();
            string nom = textNom.Text.Trim();
            string prenom = TextPrenom.Text.Trim();
            string tel = TextTel.Text.Trim();

            if (!EstEmailValide(email))
            {
                MessageBox.Show("Adresse e-mail invalide !");
                return; // Stoppe l'inscription si email incorrect
            }

            Utilisateur user = new Utilisateur(nom,mdp,email,tel,prenom);

            if (controller.SignUp(user))
            {
                MessageBox.Show("Inscription réussie !");
                this.Hide(); // cacher le formulaire d'inscription
                Login login = new Login();
                login.Show(); // rouvrir la page login
                this.Close(); // puis fermer le SignUp
            }
            else
            {
                MessageBox.Show("Échec de l'inscription.");
            }
        }
        // Bulle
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
          
            Login login = new Login();
            login.Show(); // On ouvre LoginForm
            this.Hide(); // On cache le formulaire actuel (SignUpForm)
        }
    }
}
    
