using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1.Views
{
    partial class FormVente
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelGauche;
        private System.Windows.Forms.Panel panelHaut;
        private System.Windows.Forms.DataGridView dgvVentes;
        private System.Windows.Forms.DataGridView dgvVentesClient;
        private System.Windows.Forms.TextBox txtRechercheClient;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Button btnFacture;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Button btnEnvoyerEmail;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelGauche = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEnvoyerEmail = new System.Windows.Forms.Button();
            this.btnFacture = new System.Windows.Forms.Button();
            this.panelHaut = new System.Windows.Forms.Panel();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRechercheClient = new System.Windows.Forms.TextBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.dgvVentes = new System.Windows.Forms.DataGridView();
            this.dgvVentesClient = new System.Windows.Forms.DataGridView();
            this.lblClient = new System.Windows.Forms.Label();
            this.panelGauche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelHaut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentesClient)).BeginInit();
            this.SuspendLayout();
            // 
            // panelGauche
            // 
            this.panelGauche.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelGauche.Controls.Add(this.pictureBox1);
            this.panelGauche.Controls.Add(this.label1);
            this.panelGauche.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelGauche.Location = new System.Drawing.Point(0, 0);
            this.panelGauche.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelGauche.Name = "panelGauche";
            this.panelGauche.Size = new System.Drawing.Size(200, 583);
            this.panelGauche.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(68, 42);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(62, 51);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(166, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "GESTION VENTE";
            // 
            // btnEnvoyerEmail
            // 
            this.btnEnvoyerEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnvoyerEmail.Location = new System.Drawing.Point(491, 498);
            this.btnEnvoyerEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEnvoyerEmail.Name = "btnEnvoyerEmail";
            this.btnEnvoyerEmail.Size = new System.Drawing.Size(150, 40);
            this.btnEnvoyerEmail.TabIndex = 7;
            this.btnEnvoyerEmail.Text = "Envoyer par Email";
            this.btnEnvoyerEmail.Visible = false;
            this.btnEnvoyerEmail.Click += new System.EventHandler(this.btnEnvoyerEmail_Click);
            // 
            // btnFacture
            // 
            this.btnFacture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFacture.Location = new System.Drawing.Point(874, 498);
            this.btnFacture.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFacture.Name = "btnFacture";
            this.btnFacture.Size = new System.Drawing.Size(150, 40);
            this.btnFacture.TabIndex = 6;
            this.btnFacture.Text = "Générer Facture";
            this.btnFacture.Visible = false;
            this.btnFacture.Click += new System.EventHandler(this.btnFacture_Click);
            // 
            // panelHaut
            // 
            this.panelHaut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelHaut.Controls.Add(this.lblRecherche);
            this.panelHaut.Controls.Add(this.txtRechercheClient);
            this.panelHaut.Controls.Add(this.btnRechercher);
            this.panelHaut.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHaut.Location = new System.Drawing.Point(200, 0);
            this.panelHaut.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelHaut.Name = "panelHaut";
            this.panelHaut.Size = new System.Drawing.Size(1229, 48);
            this.panelHaut.TabIndex = 1;
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new System.Drawing.Point(20, 16);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(117, 16);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "Rechercher client :";
            // 
            // txtRechercheClient
            // 
            this.txtRechercheClient.Location = new System.Drawing.Point(155, 12);
            this.txtRechercheClient.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRechercheClient.Name = "txtRechercheClient";
            this.txtRechercheClient.Size = new System.Drawing.Size(200, 22);
            this.txtRechercheClient.TabIndex = 1;
            // 
            // btnRechercher
            // 
            this.btnRechercher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRechercher.FlatAppearance.BorderSize = 0;
            this.btnRechercher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechercher.ForeColor = System.Drawing.Color.White;
            this.btnRechercher.Location = new System.Drawing.Point(370, 10);
            this.btnRechercher.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(100, 24);
            this.btnRechercher.TabIndex = 2;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = false;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // dgvVentes
            // 
            this.dgvVentes.AllowUserToAddRows = false;
            this.dgvVentes.AllowUserToDeleteRows = false;
            this.dgvVentes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVentes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentes.BackgroundColor = System.Drawing.Color.White;
            this.dgvVentes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVentes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvVentes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvVentes.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvVentes.EnableHeadersVisualStyles = false;
            this.dgvVentes.Location = new System.Drawing.Point(206, 53);
            this.dgvVentes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvVentes.Name = "dgvVentes";
            this.dgvVentes.RowHeadersWidth = 51;
            this.dgvVentes.Size = new System.Drawing.Size(1220, 240);
            this.dgvVentes.TabIndex = 3;
            // 
            // dgvVentesClient
            // 
            this.dgvVentesClient.AllowUserToAddRows = false;
            this.dgvVentesClient.AllowUserToDeleteRows = false;
            this.dgvVentesClient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVentesClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentesClient.Location = new System.Drawing.Point(206, 320);
            this.dgvVentesClient.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvVentesClient.Name = "dgvVentesClient";
            this.dgvVentesClient.ReadOnly = true;
            this.dgvVentesClient.RowHeadersWidth = 51;
            this.dgvVentesClient.Size = new System.Drawing.Size(1220, 160);
            this.dgvVentesClient.TabIndex = 5;
            this.dgvVentesClient.Visible = false;
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblClient.Location = new System.Drawing.Point(200, 559);
            this.lblClient.Name = "lblClient";
            this.lblClient.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblClient.Size = new System.Drawing.Size(10, 24);
            this.lblClient.TabIndex = 4;
            this.lblClient.Visible = false;
            // 
            // FormVente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1429, 583);
            this.Controls.Add(this.btnEnvoyerEmail);
            this.Controls.Add(this.btnFacture);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.dgvVentesClient);
            this.Controls.Add(this.dgvVentes);
            this.Controls.Add(this.panelHaut);
            this.Controls.Add(this.panelGauche);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormVente";
            this.Text = "Gestion des Ventes";
            this.panelGauche.ResumeLayout(false);
            this.panelGauche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelHaut.ResumeLayout(false);
            this.panelHaut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentesClient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}