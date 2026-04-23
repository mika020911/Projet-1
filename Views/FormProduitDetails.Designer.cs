using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace WindowsFormsApp1.Views
{
    partial class FormProduitDetails
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblPrixUnitaire;
        private System.Windows.Forms.TextBox txtPrixUnitaire;
        private System.Windows.Forms.Label lblTaille;
        private System.Windows.Forms.TextBox txtTaille;
        private System.Windows.Forms.Label lblCouleur;
        private System.Windows.Forms.TextBox txtCouleur;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox comboCategorie;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnActualiser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNom = new System.Windows.Forms.Label();
            txtNom = new TextBox();
            lblDescription = new System.Windows.Forms.Label();
            txtDescription = new TextBox();
            lblPrixUnitaire = new System.Windows.Forms.Label();
            txtPrixUnitaire = new TextBox();
            lblTaille = new System.Windows.Forms.Label();
            txtTaille = new TextBox();
            lblCouleur = new System.Windows.Forms.Label();
            txtCouleur = new TextBox();
            lblCategorie = new System.Windows.Forms.Label();
            comboCategorie = new ComboBox();
            btnEnregistrer = new Button();
            btnActualiser = new Button();
            SuspendLayout();
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(12, 15);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(45, 20);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom:";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(120, 12);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(250, 27);
            txtNom.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 50);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(88, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(120, 47);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(250, 31);
            txtDescription.TabIndex = 3;
            // 
            // lblPrixUnitaire
            // 
            lblPrixUnitaire.AutoSize = true;
            lblPrixUnitaire.Location = new Point(12, 91);
            lblPrixUnitaire.Name = "lblPrixUnitaire";
            lblPrixUnitaire.Size = new Size(92, 20);
            lblPrixUnitaire.TabIndex = 4;
            lblPrixUnitaire.Text = "Prix Unitaire:";
            lblPrixUnitaire.Click += lblPrixUnitaire_Click;
            // 
            // txtPrixUnitaire
            // 
            txtPrixUnitaire.Location = new Point(120, 91);
            txtPrixUnitaire.Name = "txtPrixUnitaire";
            txtPrixUnitaire.Size = new Size(100, 27);
            txtPrixUnitaire.TabIndex = 5;
            // 
            // lblTaille
            // 
            lblTaille.AutoSize = true;
            lblTaille.Location = new Point(12, 129);
            lblTaille.Name = "lblTaille";
            lblTaille.Size = new Size(46, 20);
            lblTaille.TabIndex = 6;
            lblTaille.Text = "Taille:";
            // 
            // txtTaille
            // 
            txtTaille.Location = new Point(120, 129);
            txtTaille.Name = "txtTaille";
            txtTaille.Size = new Size(100, 27);
            txtTaille.TabIndex = 7;
            // 
            // lblCouleur
            // 
            lblCouleur.AutoSize = true;
            lblCouleur.Location = new Point(12, 167);
            lblCouleur.Name = "lblCouleur";
            lblCouleur.Size = new Size(63, 20);
            lblCouleur.TabIndex = 8;
            lblCouleur.Text = "Couleur:";
            // 
            // txtCouleur
            // 
            txtCouleur.Location = new Point(120, 167);
            txtCouleur.Name = "txtCouleur";
            txtCouleur.Size = new Size(100, 27);
            txtCouleur.TabIndex = 9;
            // 
            // lblCategorie
            // 
            lblCategorie.AutoSize = true;
            lblCategorie.Location = new Point(12, 214);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(77, 20);
            lblCategorie.TabIndex = 10;
            lblCategorie.Text = "Catégorie:";
            // 
            // comboCategorie
            // 
            comboCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCategorie.FormattingEnabled = true;
            comboCategorie.Items.AddRange(new object[] { "T-shirt", "Pantalon", "Chaussures", "Veste", "Accessoire" });
            comboCategorie.Location = new Point(120, 214);
            comboCategorie.Name = "comboCategorie";
            comboCategorie.Size = new Size(150, 28);
            comboCategorie.TabIndex = 11;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(120, 260);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(100, 30);
            btnEnregistrer.TabIndex = 12;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(230, 260);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(100, 30);
            btnActualiser.TabIndex = 13;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // FormProduitDetails
            // 
            ClientSize = new Size(400, 310);
            Controls.Add(btnActualiser);
            Controls.Add(btnEnregistrer);
            Controls.Add(comboCategorie);
            Controls.Add(lblCategorie);
            Controls.Add(txtCouleur);
            Controls.Add(lblCouleur);
            Controls.Add(txtTaille);
            Controls.Add(lblTaille);
            Controls.Add(txtPrixUnitaire);
            Controls.Add(lblPrixUnitaire);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtNom);
            Controls.Add(lblNom);
            Name = "FormProduitDetails";
            Text = "Détails du produit";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}