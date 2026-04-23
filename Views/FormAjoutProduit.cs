using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MagasinVetementsApp.Models;
using MagasinVetementsApp.Controllers;

namespace WindowsFormsApp1.Views
{
    public partial class FormAjoutProduit : Form
    {
        private ProduitController produitController = new ProduitController();

        public Produit ProduitSelectionne { get; private set; }

        public FormAjoutProduit()
        {
            InitializeComponent();
            StyliserControles();
            ChargerProduits();
            ConfigurerDataGridView();
        }

        public FormAjoutProduit(Produit produit) : this()
        {
            if (produit != null)
            {
                foreach (DataGridViewRow row in dgvProduits.Rows)
                {
                    if (row.DataBoundItem is Produit p && p.Id_Produit == produit.Id_Produit)
                    {
                        row.Selected = true;
                        dgvProduits.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }

        private void StyliserControles()
        {
            // Style général du formulaire
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);

            // Style des panels
            panelGauche.BackColor = Color.FromArgb(240, 240, 240);
            panelHaut.BackColor = Color.FromArgb(240, 240, 240);

            // Style des boutons
            btnValider.BackColor = Color.FromArgb(40, 167, 69);
            btnValider.ForeColor = Color.White;
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            btnAnnuler.BackColor = Color.FromArgb(108, 117, 125);
            btnAnnuler.ForeColor = Color.White;
            btnAnnuler.FlatStyle = FlatStyle.Flat;
            btnAnnuler.FlatAppearance.BorderSize = 0;
            btnAnnuler.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            btnActualiser.BackColor = Color.FromArgb(0, 122, 204);
            btnActualiser.ForeColor = Color.White;
            btnActualiser.FlatStyle = FlatStyle.Flat;
            btnActualiser.FlatAppearance.BorderSize = 0;
            btnActualiser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            // Style du DataGridView
            StyliserDataGridView();
        }

        private void StyliserDataGridView()
        {
            dgvProduits.BackgroundColor = Color.White;
            dgvProduits.BorderStyle = BorderStyle.None;
            dgvProduits.EnableHeadersVisualStyles = false;
            dgvProduits.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvProduits.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProduits.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvProduits.ColumnHeadersHeight = 30;
            dgvProduits.DefaultCellStyle.BackColor = Color.White;
            dgvProduits.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvProduits.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 230, 230);
            dgvProduits.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dgvProduits.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgvProduits.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvProduits.RowHeadersVisible = false;
            dgvProduits.RowTemplate.Height = 28;
            dgvProduits.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void ChargerProduits()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                List<Produit> produits = produitController.GetProduitsRecus();
                dgvProduits.DataSource = produits;

                if (produits.Count == 0)
                {
                    var lblAucunProduit = new Label
                    {
                        Text = "Aucun produit disponible",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill
                    };

                    dgvProduits.Controls.Add(lblAucunProduit);
                    dgvProduits.Enabled = false;
                }
                else
                {
                    dgvProduits.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des produits: {ex.Message}",
                              "Erreur",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (dgvProduits.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un produit.",
                              "Sélection requise",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            ProduitSelectionne = dgvProduits.SelectedRows[0].DataBoundItem as Produit;
            if (ProduitSelectionne != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de la sélection du produit.",
                              "Erreur",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerProduits();

            var notification = new ToolTip
            {
                ToolTipTitle = "Actualisation réussie",
                IsBalloon = true,
                ToolTipIcon = ToolTipIcon.Info
            };
            notification.Show("La liste des produits a été actualisée.",
                            btnActualiser,
                            Point.Empty,
                            2000);
        }
        private void AjusterLargeurColonnes()
        {
            // Vérifier si le DataGridView et ses colonnes existent
            if (dgvProduits == null || dgvProduits.Columns.Count == 0)
                return;

            int totalWidth = dgvProduits.Width - SystemInformation.VerticalScrollBarWidth;

            // Vérifier l'existence de chaque colonne avant d'y accéder
            if (dgvProduits.Columns["Nom"] != null)
                dgvProduits.Columns["Nom"].Width = (int)(totalWidth * 0.25);

            if (dgvProduits.Columns["Description"] != null)
                dgvProduits.Columns["Description"].Width = (int)(totalWidth * 0.30);

            if (dgvProduits.Columns["Categorie"] != null)
                dgvProduits.Columns["Categorie"].Width = (int)(totalWidth * 0.15);

            if (dgvProduits.Columns["Prix_Unitaire"] != null)
                dgvProduits.Columns["Prix_Unitaire"].Width = (int)(totalWidth * 0.15);

            if (dgvProduits.Columns["Stock"] != null)
                dgvProduits.Columns["Stock"].Width = (int)(totalWidth * 0.15);
        }

        private void ConfigurerDataGridView()
        {
            dgvProduits.AutoGenerateColumns = false;
            dgvProduits.Columns.Clear();

            // Créer les colonnes
            dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nom",
                DataPropertyName = "Nom",
                HeaderText = "Nom du produit"
            });

            dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                DataPropertyName = "Description",
                HeaderText = "Description"
            });

            dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categorie",
                DataPropertyName = "Categorie",
                HeaderText = "Catégorie"
            });

            dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Prix_Unitaire",
                DataPropertyName = "Prix_Unitaire",
                HeaderText = "Prix Unitaire",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvProduits.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                DataPropertyName = "Stock",
                HeaderText = "Stock"
            });

            // Maintenant que toutes les colonnes sont créées, ajuster leur largeur
            AjusterLargeurColonnes();

            // Double buffering
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null,
                dgvProduits,
                new object[] { true });
        }
        private void dgvProduits_SizeChanged(object sender, EventArgs e)
        {
            if (dgvProduits != null && dgvProduits.Columns.Count > 0)
            {
                AjusterLargeurColonnes();
            }
        }
    }
}