using System.Drawing;
using System.Windows.Forms;

namespace MagasinVetementsApp.Views
{
    partial class FormAjoutClient
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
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
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            btnAjouter = new Button();
            dgvClients = new DataGridView();
            txtRecherche = new TextBox();
            btnRechercher = new Button();
            lblNom = new Label();
            lblPrenom = new Label();
            lblTelephone = new Label();
            lblEmail = new Label();
            lblRecherche = new Label();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtNom
            // 
            txtNom.Location = new Point(103, 168);
            txtNom.Margin = new Padding(3, 4, 3, 4);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(250, 29);
            txtNom.TabIndex = 1;
            txtNom.KeyPress += txtNom_KeyPress;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(103, 231);
            txtPrenom.Margin = new Padding(3, 4, 3, 4);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(250, 29);
            txtPrenom.TabIndex = 2;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(103, 294);
            txtTelephone.Margin = new Padding(3, 4, 3, 4);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(250, 29);
            txtTelephone.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(103, 361);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 29);
            txtEmail.TabIndex = 4;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(103, 435);
            btnAjouter.Margin = new Padding(3, 4, 3, 4);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(250, 40);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "AJOUTER CLIENT";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // dgvClients
            // 
            dgvClients.AllowUserToAddRows = false;
            dgvClients.AllowUserToDeleteRows = false;
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Dock = DockStyle.Fill;
            dgvClients.Location = new Point(0, 0);
            dgvClients.Margin = new Padding(3, 4, 3, 4);
            dgvClients.Name = "dgvClients";
            dgvClients.ReadOnly = true;
            dgvClients.RowHeadersWidth = 51;
            dgvClients.RowTemplate.Height = 25;
            dgvClients.Size = new Size(1072, 669);
            dgvClients.TabIndex = 0;
            dgvClients.CellContentClick += dgvClients_CellContentClick;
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
            lblNom.Location = new Point(46, 174);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(57, 23);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom :";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(24, 237);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(79, 23);
            lblPrenom.TabIndex = 0;
            lblPrenom.Text = "Prénom :";
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(6, 294);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(97, 23);
            lblTelephone.TabIndex = 0;
            lblTelephone.Text = "Téléphone :";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(43, 361);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(60, 23);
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
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblNom);
            panel1.Controls.Add(txtNom);
            panel1.Controls.Add(btnAjouter);
            panel1.Controls.Add(lblPrenom);
            panel1.Controls.Add(txtPrenom);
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
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(123, 120);
            label1.Name = "label1";
            label1.Size = new Size(202, 28);
            label1.TabIndex = 7;
            label1.Text = "GESTION DE CLIENT";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
           // pictureBox1.Image = MagasinVetementApp.Properties.Resources.client;//////////
            pictureBox1.Location = new Point(185, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(55, 71);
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
            panel3.Controls.Add(dgvClients);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(400, 60);
            panel3.Name = "panel3";
            panel3.Size = new Size(1072, 669);
            panel3.TabIndex = 8;
            // 
            // pictureBox2
            // 
           // pictureBox2.Image = magasin_vetement.Properties.Resources.client;///////////
            pictureBox2.Location = new Point(190, 46);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(55, 71);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // FormAjoutClient
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1472, 749);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormAjoutClient";
            Padding = new Padding(0, 0, 0, 20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Clients";
            Load += FormAjoutClient_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }
        private PictureBox pictureBox2;
    }
}