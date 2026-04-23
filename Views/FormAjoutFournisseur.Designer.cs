using System.Drawing;
using System.Windows.Forms;

namespace MagasinVetementsApp.Views
{
    partial class FormAjoutFournisseur
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.DataGridView dgvFournisseurs;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;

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
            txtNom = new TextBox();
            txtAdresse = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            btnAjouter = new Button();
            dgvFournisseurs = new DataGridView();
            txtRecherche = new TextBox();
            btnRechercher = new Button();
            lblNom = new Label();
            lblAdresse = new Label();
            lblTelephone = new Label();
            lblEmail = new Label();
            lblRecherche = new Label();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvFournisseurs).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // txtNom
            // 
            txtNom.Location = new Point(104, 192);
            txtNom.Margin = new Padding(3, 4, 3, 4);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(250, 29);
            txtNom.TabIndex = 1;
            txtNom.KeyPress += txtNom_KeyPress;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(104, 254);
            txtAdresse.Margin = new Padding(3, 4, 3, 4);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.Size = new Size(250, 29);
            txtAdresse.TabIndex = 2;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(104, 318);
            txtTelephone.Margin = new Padding(3, 4, 3, 4);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(250, 29);
            txtTelephone.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(104, 384);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 29);
            txtEmail.TabIndex = 4;
            // 
            // btnAjouter
            // 
            btnAjouter.FlatStyle = FlatStyle.Popup;
            btnAjouter.Font = new Font("Castellar", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouter.Location = new Point(104, 479);
            btnAjouter.Margin = new Padding(3, 4, 3, 4);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(250, 40);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "AJOUTER FOURNISSEUR";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // dgvFournisseurs
            // 
            dgvFournisseurs.AllowUserToAddRows = false;
            dgvFournisseurs.AllowUserToDeleteRows = false;
            dgvFournisseurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFournisseurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFournisseurs.Dock = DockStyle.Fill;
            dgvFournisseurs.Location = new Point(0, 0);
            dgvFournisseurs.Margin = new Padding(3, 4, 3, 4);
            dgvFournisseurs.Name = "dgvFournisseurs";
            dgvFournisseurs.ReadOnly = true;
            dgvFournisseurs.RowHeadersWidth = 51;
            dgvFournisseurs.RowTemplate.Height = 25;
            dgvFournisseurs.Size = new Size(1072, 669);
            dgvFournisseurs.TabIndex = 0;
            dgvFournisseurs.CellContentClick += dgvFournisseurs_CellContentClick;
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(120, 15);
            txtRecherche.Margin = new Padding(3, 4, 3, 4);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(250, 29);
            txtRecherche.TabIndex = 1;
            // 
            // btnRechercher
            // 
            btnRechercher.Location = new Point(380, 15);
            btnRechercher.Margin = new Padding(3, 4, 3, 4);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(100, 30);
            btnRechercher.TabIndex = 2;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = false;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNom.Location = new Point(38, 193);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(65, 28);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom :";
            lblNom.Click += lblNom_Click;
            // 
            // lblAdresse
            // 
            lblAdresse.AutoSize = true;
            lblAdresse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdresse.Location = new Point(11, 255);
            lblAdresse.Name = "lblAdresse";
            lblAdresse.Size = new Size(89, 28);
            lblAdresse.TabIndex = 0;
            lblAdresse.Text = "Adresse :";
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTelephone.Location = new Point(3, 318);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(101, 25);
            lblTelephone.TabIndex = 0;
            lblTelephone.Text = "Téléphone :";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(35, 385);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(68, 28);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email :";
            // 
            // lblRecherche
            // 
            lblRecherche.AutoSize = true;
            lblRecherche.Location = new Point(15, 20);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Size = new Size(98, 23);
            lblRecherche.TabIndex = 0;
            lblRecherche.Text = "Recherche :";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(240, 240, 240);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblNom);
            panel1.Controls.Add(txtNom);
            panel1.Controls.Add(btnAjouter);
            panel1.Controls.Add(lblAdresse);
            panel1.Controls.Add(txtAdresse);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblTelephone);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtTelephone);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(400, 729);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = Cursors.Cross;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(99, 121);
            label1.Name = "label1";
            label1.Size = new Size(269, 28);
            label1.TabIndex = 7;
            label1.Text = "GESTION DE FOURNISSEUR";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
           // pictureBox1.Image = magasin_vetement.Properties.Resources.fournisseur1;////
            pictureBox1.Location = new Point(180, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(78, 70);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(240, 240, 240);
            panel2.Controls.Add(lblRecherche);
            panel2.Controls.Add(btnRechercher);
            panel2.Controls.Add(txtRecherche);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(400, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(12);
            panel2.Size = new Size(1072, 60);
            panel2.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvFournisseurs);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(400, 60);
            panel3.Name = "panel3";
            panel3.Size = new Size(1072, 669);
            panel3.TabIndex = 8;
            // 
            // FormAjoutFournisseur
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1472, 749);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormAjoutFournisseur";
            Padding = new Padding(0, 0, 0, 20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Fournisseurs";
            Load += FormAjoutFournisseur_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFournisseurs).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }
        private PictureBox pictureBox1;
        private Label label1;
    }
}