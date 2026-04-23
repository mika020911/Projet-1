using System;
using System.Windows.Forms;
using MagasinVetementsApp.Models;
using MagasinVetementsApp.Controllers;

namespace WindowsFormsApp1.Views
{
    public partial class FormProduitDetails : Form
    {
        private Produit produit;

        public FormProduitDetails()
        {
            InitializeComponent();
            produit = new Produit();
        }


        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // Validation étendue
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.");
                return;
            }

            if (!decimal.TryParse(txtPrixUnitaire.Text, out decimal prix) || prix <= 0)
            {
                MessageBox.Show("Prix unitaire invalide. Doit être un nombre positif.");
                return;
            }
            produit.Categorie = comboCategorie.SelectedItem?.ToString() ?? string.Empty;

            produit.Nom = txtNom.Text;
            produit.Description = txtDescription.Text;
            produit.Taille = txtTaille.Text;
            produit.Couleur = txtCouleur.Text;
            produit.Prix_Unitaire = prix;

            // Ferme avec OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Nouvelle méthode pour le bouton d'actualisation
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            // Réinitialiser les champs
            txtNom.Text = "";
            txtDescription.Text = "";
            txtPrixUnitaire.Text = "";
            txtTaille.Text = "";
            txtCouleur.Text = "";

            MessageBox.Show("Formulaire réinitialisé!");
        }

        public Produit GetProduit()
        {
            produit.Categorie = comboCategorie.SelectedItem?.ToString() ?? string.Empty;
            return produit;
        }

        private void lblPrixUnitaire_Click(object sender, EventArgs e)
        {

        }
    }
}