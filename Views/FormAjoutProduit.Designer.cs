using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1.Views
{
    partial class FormAjoutProduit
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelGauche;
        private System.Windows.Forms.Panel panelHaut;
        private System.Windows.Forms.DataGridView dgvProduits;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnActualiser;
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
            panelGauche = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panelHaut = new Panel();
            dgvProduits = new DataGridView();
            btnValider = new Button();
            btnAnnuler = new Button();
            btnActualiser = new Button();
            panelGauche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduits).BeginInit();
            SuspendLayout();
            // 
            // panelGauche
            // 
            panelGauche.BackColor = Color.FromArgb(240, 240, 240);
            panelGauche.Controls.Add(pictureBox1);
            panelGauche.Controls.Add(label1);
            panelGauche.Dock = DockStyle.Left;
            panelGauche.Location = new Point(0, 0);
            panelGauche.Name = "panelGauche";
            panelGauche.Size = new Size(200, 459);
            panelGauche.TabIndex = 0;
            // 
            // pictureBox1
            // 
           // pictureBox1.Image = magasin_vetement.Properties.Resources.produit;////
            pictureBox1.Location = new Point(50, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 153);
            label1.Name = "label1";
            label1.Size = new Size(110, 28);
            label1.TabIndex = 1;
            label1.Text = "PRODUITS";
            // 
            // panelHaut
            // 
            panelHaut.BackColor = Color.FromArgb(240, 240, 240);
            panelHaut.Dock = DockStyle.Top;
            panelHaut.Location = new Point(200, 0);
            panelHaut.Name = "panelHaut";
            panelHaut.Size = new Size(1040, 60);
            panelHaut.TabIndex = 1;
            // 
            // dgvProduits
            // 
            dgvProduits.AllowUserToAddRows = false;
            dgvProduits.AllowUserToDeleteRows = false;
            dgvProduits.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProduits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduits.Location = new Point(206, 66);
            dgvProduits.Name = "dgvProduits";
            dgvProduits.ReadOnly = true;
            dgvProduits.RowHeadersWidth = 51;
            dgvProduits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduits.Size = new Size(1022, 350);
            dgvProduits.TabIndex = 2;
            dgvProduits.SizeChanged += dgvProduits_SizeChanged;
            // 
            // btnValider
            // 
            btnValider.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnValider.Location = new Point(1000, 380);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(100, 50);
            btnValider.TabIndex = 3;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAnnuler.Location = new Point(1120, 380);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(100, 50);
            btnAnnuler.TabIndex = 4;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnActualiser.Location = new Point(206, 380);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(120, 50);
            btnActualiser.TabIndex = 5;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // FormAjoutProduit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 459);
            Controls.Add(btnActualiser);
            Controls.Add(btnAnnuler);
            Controls.Add(btnValider);
            Controls.Add(dgvProduits);
            Controls.Add(panelHaut);
            Controls.Add(panelGauche);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAjoutProduit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sélectionner un produit";
            panelGauche.ResumeLayout(false);
            panelGauche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduits).EndInit();
            ResumeLayout(false);
        }
    }
}