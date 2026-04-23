using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1.Views
{
    partial class FormCommande
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnCommandeClient;
        private System.Windows.Forms.Button btnCommandeFournisseur;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox comboClient;
        private System.Windows.Forms.Label lblFournisseur;
        private System.Windows.Forms.ComboBox comboFournisseur;
        private System.Windows.Forms.Button btnAjouterProduit;
        private System.Windows.Forms.TextBox txtProduitAjoute;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.NumericUpDown numericQuantite;
        private System.Windows.Forms.Label lblPrixAchat;
        private System.Windows.Forms.TextBox txtPrixAchat;
        private System.Windows.Forms.Button btnValiderCommande;
        private System.Windows.Forms.Label lblStockDisponible;
        private System.Windows.Forms.DataGridView dgvCommandesFournisseurs;
        private System.Windows.Forms.ComboBox comboFiltreCategorie;
        private System.Windows.Forms.Label lblFiltreCategorie;
        private System.Windows.Forms.TextBox txtRechercheProduitsClient;
        private System.Windows.Forms.DataGridView dgvProduitsClient;
        private System.Windows.Forms.Label lblRechercheProduitsClient;
        private System.Windows.Forms.ComboBox comboFiltreCategorieClient;
        private System.Windows.Forms.Label lblFiltreCategorieClient;
        private System.Windows.Forms.DateTimePicker datePickerCommande;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnCommandeClient = new Button();
            btnCommandeFournisseur = new Button();
            lblClient = new Label();
            comboClient = new ComboBox();
            lblFournisseur = new Label();
            comboFournisseur = new ComboBox();
            btnAjouterProduit = new Button();
            txtProduitAjoute = new TextBox();
            lblQuantite = new Label();
            numericQuantite = new NumericUpDown();
            lblPrixAchat = new Label();
            txtPrixAchat = new TextBox();
            btnValiderCommande = new Button();
            lblStockDisponible = new Label();
            datePickerCommande = new DateTimePicker();
            comboFiltreCategorie = new ComboBox();
            lblFiltreCategorie = new Label();
            panel2 = new Panel();
            txtRechercheProduitsClient = new TextBox();
            lblRechercheProduitsClient = new Label();
            comboFiltreCategorieClient = new ComboBox();
            lblFiltreCategorieClient = new Label();
            panel3 = new Panel();
            dgvCommandesFournisseurs = new DataGridView();
            dgvProduitsClient = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantite).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCommandesFournisseurs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduitsClient).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(240, 240, 240);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnCommandeClient);
            panel1.Controls.Add(btnCommandeFournisseur);
            panel1.Controls.Add(lblClient);
            panel1.Controls.Add(comboClient);
            panel1.Controls.Add(lblFournisseur);
            panel1.Controls.Add(comboFournisseur);
            panel1.Controls.Add(btnAjouterProduit);
            panel1.Controls.Add(txtProduitAjoute);
            panel1.Controls.Add(lblQuantite);
            panel1.Controls.Add(numericQuantite);
            panel1.Controls.Add(lblPrixAchat);
            panel1.Controls.Add(txtPrixAchat);
            panel1.Controls.Add(btnValiderCommande);
            panel1.Controls.Add(lblStockDisponible);
            panel1.Controls.Add(datePickerCommande);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(400, 729);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(99, 108);
            label1.Name = "label1";
            label1.Size = new Size(232, 25);
            label1.TabIndex = 7;
            label1.Text = "GESTION DE COMMANDE";
            // 
            // pictureBox1
            // 
           /// pictureBox1.Image = magasin_vetement.Properties.Resources.commande;///////
            pictureBox1.Location = new Point(170, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(91, 71);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnCommandeClient
            // 
            btnCommandeClient.Location = new Point(28, 160);
            btnCommandeClient.Name = "btnCommandeClient";
            btnCommandeClient.Size = new Size(150, 35);
            btnCommandeClient.TabIndex = 0;
            btnCommandeClient.Text = "Commande Client";
            btnCommandeClient.UseVisualStyleBackColor = true;
            // 
            // btnCommandeFournisseur
            // 
            btnCommandeFournisseur.Location = new Point(207, 160);
            btnCommandeFournisseur.Name = "btnCommandeFournisseur";
            btnCommandeFournisseur.Size = new Size(150, 35);
            btnCommandeFournisseur.TabIndex = 1;
            btnCommandeFournisseur.Text = "Commande Fournisseur";
            btnCommandeFournisseur.UseVisualStyleBackColor = true;
            // 
            // lblClient
            // 
            lblClient.AutoSize = true;
            lblClient.Location = new Point(157, 216);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(63, 23);
            lblClient.TabIndex = 2;
            lblClient.Text = "Client :";
            // 
            // comboClient
            // 
            comboClient.DropDownStyle = ComboBoxStyle.DropDownList;
            comboClient.FormattingEnabled = true;
            comboClient.Location = new Point(61, 256);
            comboClient.Name = "comboClient";
            comboClient.Size = new Size(250, 29);
            comboClient.TabIndex = 3;
            // 
            // lblFournisseur
            // 
            lblFournisseur.AutoSize = true;
            lblFournisseur.Location = new Point(134, 216);
            lblFournisseur.Name = "lblFournisseur";
            lblFournisseur.Size = new Size(106, 23);
            lblFournisseur.TabIndex = 4;
            lblFournisseur.Text = "Fournisseur :";
            // 
            // comboFournisseur
            // 
            comboFournisseur.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFournisseur.FormattingEnabled = true;
            comboFournisseur.Location = new Point(61, 256);
            comboFournisseur.Name = "comboFournisseur";
            comboFournisseur.Size = new Size(250, 29);
            comboFournisseur.TabIndex = 5;
            // 
            // btnAjouterProduit
            // 
            btnAjouterProduit.Location = new Point(84, 290);
            btnAjouterProduit.Name = "btnAjouterProduit";
            btnAjouterProduit.Size = new Size(100, 30);
            btnAjouterProduit.TabIndex = 6;
            btnAjouterProduit.Text = "Ajouter Produit";
            btnAjouterProduit.UseVisualStyleBackColor = true;
            // 
            // txtProduitAjoute
            // 
            txtProduitAjoute.Location = new Point(198, 292);
            txtProduitAjoute.Name = "txtProduitAjoute";
            txtProduitAjoute.ReadOnly = true;
            txtProduitAjoute.Size = new Size(100, 29);
            txtProduitAjoute.TabIndex = 7;
            // 
            // lblQuantite
            // 
            lblQuantite.AutoSize = true;
            lblQuantite.Location = new Point(44, 406);
            lblQuantite.Name = "lblQuantite";
            lblQuantite.Size = new Size(86, 23);
            lblQuantite.TabIndex = 8;
            lblQuantite.Text = "Quantité :";
            // 
            // numericQuantite
            // 
            numericQuantite.Location = new Point(134, 406);
            numericQuantite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericQuantite.Name = "numericQuantite";
            numericQuantite.Size = new Size(120, 29);
            numericQuantite.TabIndex = 9;
            numericQuantite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrixAchat
            // 
            lblPrixAchat.AutoSize = true;
            lblPrixAchat.Location = new Point(22, 458);
            lblPrixAchat.Name = "lblPrixAchat";
            lblPrixAchat.Size = new Size(108, 23);
            lblPrixAchat.TabIndex = 10;
            lblPrixAchat.Text = "Prix d'achat :";
            // 
            // txtPrixAchat
            // 
            txtPrixAchat.Location = new Point(134, 452);
            txtPrixAchat.Name = "txtPrixAchat";
            txtPrixAchat.Size = new Size(120, 29);
            txtPrixAchat.TabIndex = 11;
            // 
            // btnValiderCommande
            // 
            btnValiderCommande.BackgroundImageLayout = ImageLayout.Center;
            btnValiderCommande.FlatAppearance.MouseDownBackColor = Color.FromArgb(128, 128, 255);
            btnValiderCommande.FlatAppearance.MouseOverBackColor = Color.DeepSkyBlue;
            btnValiderCommande.Location = new Point(111, 538);
            btnValiderCommande.Name = "btnValiderCommande";
            btnValiderCommande.Size = new Size(150, 30);
            btnValiderCommande.TabIndex = 12;
            btnValiderCommande.Text = "Valider Commande";
            btnValiderCommande.UseVisualStyleBackColor = true;
            // 
            // lblStockDisponible
            // 
            lblStockDisponible.AutoSize = true;
            lblStockDisponible.Location = new Point(98, 500);
            lblStockDisponible.Name = "lblStockDisponible";
            lblStockDisponible.Size = new Size(156, 23);
            lblStockDisponible.TabIndex = 13;
            lblStockDisponible.Text = "Stock disponible : 0";
            // 
            // datePickerCommande
            // 
            datePickerCommande.Format = DateTimePickerFormat.Short;
            datePickerCommande.Location = new Point(84, 346);
            datePickerCommande.Name = "datePickerCommande";
            datePickerCommande.Size = new Size(200, 29);
            datePickerCommande.TabIndex = 22;
            datePickerCommande.ValueChanged += datePickerCommande_ValueChanged;
            // 
            // comboFiltreCategorie
            // 
            comboFiltreCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFiltreCategorie.FormattingEnabled = true;
            comboFiltreCategorie.Items.AddRange(new object[] { "Toutes catégories", "T-shirt", "Pantalon", "Chaussures", "Veste", "Accessoire" });
            comboFiltreCategorie.Location = new Point(120, 16);
            comboFiltreCategorie.Name = "comboFiltreCategorie";
            comboFiltreCategorie.Size = new Size(150, 29);
            comboFiltreCategorie.TabIndex = 15;
            comboFiltreCategorie.SelectedIndexChanged += comboFiltreCategorie_SelectedIndexChanged_1;
            // 
            // lblFiltreCategorie
            // 
            lblFiltreCategorie.AutoSize = true;
            lblFiltreCategorie.Location = new Point(15, 22);
            lblFiltreCategorie.Name = "lblFiltreCategorie";
            lblFiltreCategorie.Size = new Size(93, 23);
            lblFiltreCategorie.TabIndex = 16;
            lblFiltreCategorie.Text = "Catégorie :";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(240, 240, 240);
            panel2.Controls.Add(txtRechercheProduitsClient);
            panel2.Controls.Add(lblRechercheProduitsClient);
            panel2.Controls.Add(comboFiltreCategorieClient);
            panel2.Controls.Add(lblFiltreCategorieClient);
            panel2.Controls.Add(comboFiltreCategorie);
            panel2.Controls.Add(lblFiltreCategorie);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(400, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(12);
            panel2.Size = new Size(1049, 60);
            panel2.TabIndex = 1;
            // 
            // txtRechercheProduitsClient
            // 
            txtRechercheProduitsClient.Location = new Point(619, 15);
            txtRechercheProduitsClient.Name = "txtRechercheProduitsClient";
            txtRechercheProduitsClient.Size = new Size(200, 29);
            txtRechercheProduitsClient.TabIndex = 17;
            // 
            // lblRechercheProduitsClient
            // 
            lblRechercheProduitsClient.AutoSize = true;
            lblRechercheProduitsClient.Location = new Point(453, 18);
            lblRechercheProduitsClient.Name = "lblRechercheProduitsClient";
            lblRechercheProduitsClient.Size = new Size(160, 23);
            lblRechercheProduitsClient.TabIndex = 19;
            lblRechercheProduitsClient.Text = "Rechercher produit:";
            // 
            // comboFiltreCategorieClient
            // 
            comboFiltreCategorieClient.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFiltreCategorieClient.FormattingEnabled = true;
            comboFiltreCategorieClient.Items.AddRange(new object[] { "Toutes catégories", "T-shirt", "Pantalon", "Chaussures", "Veste", "Accessoire" });
            comboFiltreCategorieClient.Location = new Point(120, 15);
            comboFiltreCategorieClient.Name = "comboFiltreCategorieClient";
            comboFiltreCategorieClient.Size = new Size(150, 29);
            comboFiltreCategorieClient.TabIndex = 20;
            // 
            // lblFiltreCategorieClient
            // 
            lblFiltreCategorieClient.AutoSize = true;
            lblFiltreCategorieClient.Location = new Point(15, 22);
            lblFiltreCategorieClient.Name = "lblFiltreCategorieClient";
            lblFiltreCategorieClient.Size = new Size(93, 23);
            lblFiltreCategorieClient.TabIndex = 21;
            lblFiltreCategorieClient.Text = "Catégorie :";
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvCommandesFournisseurs);
            panel3.Controls.Add(dgvProduitsClient);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(400, 60);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(1049, 669);
            panel3.TabIndex = 2;
            // 
            // dgvCommandesFournisseurs
            // 
            dgvCommandesFournisseurs.AllowUserToAddRows = false;
            dgvCommandesFournisseurs.AllowUserToDeleteRows = false;
            dgvCommandesFournisseurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCommandesFournisseurs.Dock = DockStyle.Fill;
            dgvCommandesFournisseurs.Location = new Point(10, 10);
            dgvCommandesFournisseurs.Name = "dgvCommandesFournisseurs";
            dgvCommandesFournisseurs.ReadOnly = true;
            dgvCommandesFournisseurs.RowHeadersVisible = false;
            dgvCommandesFournisseurs.RowHeadersWidth = 51;
            dgvCommandesFournisseurs.Size = new Size(1029, 649);
            dgvCommandesFournisseurs.TabIndex = 14;
            dgvCommandesFournisseurs.CellContentClick += dgvCommandesFournisseurs_CellContentClick;
            // 
            // dgvProduitsClient
            // 
            dgvProduitsClient.AllowUserToAddRows = false;
            dgvProduitsClient.AllowUserToDeleteRows = false;
            dgvProduitsClient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduitsClient.Dock = DockStyle.Fill;
            dgvProduitsClient.Location = new Point(10, 10);
            dgvProduitsClient.Name = "dgvProduitsClient";
            dgvProduitsClient.ReadOnly = true;
            dgvProduitsClient.RowHeadersVisible = false;
            dgvProduitsClient.RowHeadersWidth = 51;
            dgvProduitsClient.Size = new Size(1029, 649);
            dgvProduitsClient.TabIndex = 18;
            // 
            // FormCommande
            // 
            ClientSize = new Size(1449, 749);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormCommande";
            Padding = new Padding(0, 0, 0, 20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Commandes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantite).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCommandesFournisseurs).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduitsClient).EndInit();
            ResumeLayout(false);
        }
    }
}