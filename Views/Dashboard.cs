using MagasinVetementsApp.Controller;
using MagasinVetementsApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Views;
namespace MagasinVetementsApp.Views
{
    public partial class Dashboard : Form
    {
        private DashboardController controller;
        private Utilisateur utilisateur;

        private void SetButtonImage(Button button, string imagePath, int width, int height)
        {
            if (File.Exists(imagePath))
            {
                Bitmap original = new Bitmap(imagePath);
                Bitmap resized = new Bitmap(original, new Size(width, height));
                button.Image = resized;
                button.ImageAlign = ContentAlignment.MiddleRight;
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Margin = new Padding(20);
            }
            else
            {
                MessageBox.Show($"Image introuvable : {imagePath}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public Dashboard()
        {
            InitializeComponent();
            SetButtonImage(btnDashboard, "D:\\projetC#\\MagasinVetementsApp\\asset\\home.png", 25, 25);
            SetButtonImage(btnProduit, "D:\\projetC#\\MagasinVetementsApp\\asset\\box.png", 25, 25);
            SetButtonImage(btnCommande, "D:\\projetC#\\MagasinVetementsApp\\asset\\command.png", 25, 25);
            SetButtonImage(btnVente, "D:\\projetC#\\MagasinVetementsApp\\asset\\shopping.png", 25, 25);
            SetButtonImage(btnLogOut, "D:\\projetC#\\MagasinVetementsApp\\asset\\logout.png", 25, 25);
            SetButtonImage(btnFournisseur, "D:\\projetC#\\MagasinVetementsApp\\asset\\fast-delivery.png", 25, 25);
            SetButtonImage(btnSearch, "D:\\projetC#\\MagasinVetementsApp\\asset\\search.png",25,25);
           
            pnlNav.Height = btnDashboard.Height;
            pnlNav.Top = btnDashboard.Top;
            pnlNav.Left = btnDashboard.Left;
            btnDashboard.BackColor = Color.FromArgb(46, 51, 73);
            DashContainer dashContainer = new DashContainer() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(dashContainer);
            AfficherInfos();
            dashContainer.ChargerDonnees();
            dashContainer.AfficherStatistiques();
            dashContainer.Show();


        }



        private void AfficherInfos()
        {
      //      lblName.Text = Session.UtilisateurConnecte.Nom;
      //      lblPrenom.Text = Session.UtilisateurConnecte.Prenom;
        //    lblEmail.Text = Session.UtilisateurConnecte.Email;
        //    lblNum.Text = Session.UtilisateurConnecte.Tel;

        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Ferme le formulaire actuel
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnDashboard.Height;
            pnlNav.Top = btnDashboard.Top;
            pnlNav.Left = btnDashboard.Left;
            btnDashboard.BackColor =Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Dashboard";
            pnlContent.Controls.Clear();
            DashContainer dashContainer = new DashContainer() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(dashContainer);
            dashContainer.ChargerDonnees();
            dashContainer.AfficherStatistiques();
            dashContainer.Show();
            
        }

        private void btnProduit_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnProduit.Height;
            pnlNav.Top = btnProduit.Top;
            pnlNav.Left = btnProduit.Left;
            btnProduit.BackColor = Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Produit";
            pnlContent.Controls.Clear();
           FormAjoutProduit formAjoutProduit = new FormAjoutProduit() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(formAjoutProduit);
           formAjoutProduit.Show();

        }

        private void btnFournisseur_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnFournisseur.Height;
            pnlNav.Top = btnFournisseur.Top;
            pnlNav.Left = btnFournisseur.Left;
            btnFournisseur.BackColor = Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Fournisseurs";
            pnlContent.Controls.Clear();
            FormAjoutFournisseur frmfournisseur = new FormAjoutFournisseur() {Dock = DockStyle.Fill, TopLevel= false, TopMost= true};
            pnlContent.Controls.Add(frmfournisseur);
            frmfournisseur.Show();
        }

        private void btnVente_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnVente.Height;
            pnlNav.Top = btnVente.Top;
            pnlNav.Left = btnVente.Left;
            btnVente.BackColor = Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Vente";
            pnlContent.Controls.Clear();
            FormVente frmvente = new FormVente() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(frmvente);
            frmvente.Show();

        }

        private void btnCommande_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnCommande.Height;
            pnlNav.Top = btnCommande.Top;
            pnlNav.Left = btnCommande.Left;
            btnCommande.BackColor = Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Commande";
            pnlContent.Controls.Clear();
           FormCommande frmCommande = new FormCommande() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(frmCommande);
            frmCommande.Show();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnLogOut.Height;
            pnlNav.Top = btnLogOut.Top;
            pnlNav.Left = btnLogOut.Left;
            btnLogOut.BackColor = Color.FromArgb(46, 51, 73);
        }

        private void btnDashboard_Leave(object sender, EventArgs e)
        {
            btnDashboard.BackColor = Color.FromArgb(24, 30, 54);
        }

        private void btnProduit_Leave(object sender, EventArgs e)
        {
            btnProduit.BackColor = Color.FromArgb(24, 30, 54);
        }

        private void btnFournisseur_Leave(object sender, EventArgs e)
        {
            btnFournisseur.BackColor = Color.FromArgb(24, 30, 54);  
        }

        private void btnVente_Leave(object sender, EventArgs e)
        {
            btnVente.BackColor = Color.FromArgb(24, 30, 54);
        }

        private void btnCommande_Leave(object sender, EventArgs e)
        {
            btnCommande.BackColor = Color.FromArgb(24, 30, 54); 
        }

        private void btnLogOut_Leave(object sender, EventArgs e)
        {
            btnLogOut.BackColor = Color.FromArgb(24, 30, 54);   
        }
        bool isMaximized = false;
        private void resize_Click(object sender, EventArgs e)
        {
            if (!isMaximized)
            {
                this.WindowState = FormWindowState.Maximized;
                isMaximized = true;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                isMaximized = false;
            }
        }

        private void mininm_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            pnlNav.Height = btnCommande.Height;
            pnlNav.Top = btnCommande.Top;
            pnlNav.Left = btnCommande.Left;
            btnCommande.BackColor = Color.FromArgb(46, 51, 73);

            labelTitle.Text = "Client";
            pnlContent.Controls.Clear();
            FormAjoutClient frmajoutclient = new FormAjoutClient() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            pnlContent.Controls.Add(frmajoutclient);
            frmajoutclient.Show();

        }
    }
}
