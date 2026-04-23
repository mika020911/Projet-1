using MagasinVetementsApp.Controllers;
using MagasinVetementsApp.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MagasinVetementsApp.Views
{
    public partial class FormAjoutFournisseur : Form
    {
        private FournisseurController fournisseurController = new FournisseurController();
        private Fournisseur fournisseurSelectionne = null;

        public FormAjoutFournisseur()
        {
            InitializeComponent();
            this.BackColor = Color.White;
        }

        private void FormAjoutFournisseur_Load(object sender, EventArgs e)
        {
            ConfigurerDataGridView();
            ChargerFournisseurs();
            StyliserControles();
        }

        private void StyliserControles()
        {
            // Style général du formulaire
            this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.BackColor = Color.White;

            // Style des labels et textbox dans le panel1
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Label label)
                {
                    label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
                    label.ForeColor = Color.FromArgb(64, 64, 64); // Gris foncé
                }
                else if (ctrl is TextBox textBox)
                {
                    textBox.Font = new Font("Segoe UI", 9.75F);
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.FromArgb(64, 64, 64);
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.Height = 28; // Hauteur uniforme
                }
            }

            // Style des boutons principaux
            btnAjouter.BackColor = Color.FromArgb(0, 122, 204); // Bleu
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAjouter.Height = 32;

            btnRechercher.BackColor = Color.FromArgb(0, 122, 204); // Bleu
            btnRechercher.ForeColor = Color.White;
            btnRechercher.FlatStyle = FlatStyle.Flat;
            btnRechercher.FlatAppearance.BorderSize = 0;
            btnRechercher.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnRechercher.Height = 32;

            // Style du DataGridView - Suppression de la couleur de sélection
            dgvFournisseurs.BackgroundColor = Color.White;
            dgvFournisseurs.BorderStyle = BorderStyle.None;
            dgvFournisseurs.EnableHeadersVisualStyles = false;

            // Style des en-têtes
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204); // Bleu
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvFournisseurs.ColumnHeadersHeight = 30;

            // Style des cellules - Pas de couleur de sélection visible
            dgvFournisseurs.DefaultCellStyle.BackColor = Color.White;
            dgvFournisseurs.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64); // Gris foncé
            dgvFournisseurs.DefaultCellStyle.SelectionBackColor = Color.White; // Blanc = pas de couleur de sélection
            dgvFournisseurs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64); // Même couleur que non sélectionné
            dgvFournisseurs.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);

            // Désactivation des lignes alternées
            dgvFournisseurs.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            // Apparence générale
            dgvFournisseurs.RowHeadersVisible = false;
            dgvFournisseurs.RowTemplate.Height = 28;
            dgvFournisseurs.GridColor = Color.FromArgb(230, 230, 230); // Gris très clair pour les lignes

            // Style des boutons dans le DataGridView (Modifier/Supprimer)
            foreach (DataGridViewColumn column in dgvFournisseurs.Columns)
            {
                if (column is DataGridViewButtonColumn btnColumn)
                {
                    // Style de base commun
                    btnColumn.FlatStyle = FlatStyle.Flat;
                    btnColumn.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                    // Bouton Modifier
                    if (btnColumn.Name == "Modifier")
                    {
                        btnColumn.DefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204); // Bleu
                        btnColumn.DefaultCellStyle.ForeColor = Color.White;
                    }
                    // Bouton Supprimer
                    else if (btnColumn.Name == "Supprimer")
                    {
                        btnColumn.DefaultCellStyle.BackColor = Color.FromArgb(192, 0, 0); // Rouge
                        btnColumn.DefaultCellStyle.ForeColor = Color.White;
                    }

                    btnColumn.DefaultCellStyle.SelectionBackColor = btnColumn.DefaultCellStyle.BackColor;
                }
                dgvFournisseurs.Invalidate();
            }
        }

        private void ConfigurerStyleDataGridView()
        {
            // Couleurs professionnelles
            Color couleurEntete = Color.FromArgb(51, 51, 76);
            Color couleurAlternance = Color.FromArgb(240, 240, 245);

            dgvFournisseurs.EnableHeadersVisualStyles = false;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.BackColor = couleurEntete;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFournisseurs.ColumnHeadersHeight = 35;

            dgvFournisseurs.AlternatingRowsDefaultCellStyle.BackColor = couleurAlternance;
            dgvFournisseurs.RowTemplate.Height = 30;

            dgvFournisseurs.BorderStyle = BorderStyle.None;
            dgvFournisseurs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFournisseurs.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void ConfigurerDataGridView()
        {
            dgvFournisseurs.AutoGenerateColumns = false;
            dgvFournisseurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFournisseurs.Columns.Clear();

            // Colonnes de données
            dgvFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_Fournisseur",
                HeaderText = "ID",
                DataPropertyName = "Id_Fournisseur",
                Visible = false
            });

            dgvFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nom_Fournisseur",
                HeaderText = "Nom",
                DataPropertyName = "Nom_Fournisseur",
                Width = 150
            });

            dgvFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Adresse",
                HeaderText = "Adresse",
                DataPropertyName = "Adresse",
                Width = 200
            });

            dgvFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telephone",
                HeaderText = "Téléphone",
                DataPropertyName = "Telephone",
                Width = 120
            });

            dgvFournisseurs.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                DataPropertyName = "Email",
                Width = 150
            });

            // Colonnes de boutons
            var btnModifier = new DataGridViewButtonColumn
            {
                Name = "Modifier",
                HeaderText = "Action",
                Text = "Modifier",
                UseColumnTextForButtonValue = true,
                Width = 80,
                FlatStyle = FlatStyle.Flat
            };
            btnModifier.DefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            btnModifier.DefaultCellStyle.ForeColor = Color.White;
            btnModifier.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvFournisseurs.Columns.Add(btnModifier);

            var btnSupprimer = new DataGridViewButtonColumn
            {
                Name = "Supprimer",
                HeaderText = "Action",
                Text = "Supprimer",
                UseColumnTextForButtonValue = true,
                Width = 80,
                FlatStyle = FlatStyle.Flat
            };
            btnSupprimer.DefaultCellStyle.BackColor = Color.FromArgb(192, 0, 0);
            btnSupprimer.DefaultCellStyle.ForeColor = Color.White;
            btnSupprimer.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvFournisseurs.Columns.Add(btnSupprimer);
        }

        private void ChargerFournisseurs()
        {
            var fournisseurs = fournisseurController.GetAll();
            dgvFournisseurs.DataSource = fournisseurs;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!EstNomValide(txtNom.Text))
            {
                MessageBox.Show("Le nom du fournisseur doit être en lettres majuscules.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!EstNumeroTelephoneValide(txtTelephone.Text))
            {
                MessageBox.Show("Le numéro doit contenir exactement 10 chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !EstEmailValide(txtEmail.Text))
            {
                MessageBox.Show("L'email doit être valide (ex: contact@domaine.com).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var fournisseur = new Fournisseur
            {
                Nom_Fournisseur = txtNom.Text.Trim().ToUpper(),
                Adresse = txtAdresse.Text.Trim(),
                Telephone = txtTelephone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
            };

            if (fournisseurSelectionne != null)
            {
                // Mise à jour du fournisseur existant
                fournisseur.Id_Fournisseur = fournisseurSelectionne.Id_Fournisseur;
                if (fournisseurController.ModifierFournisseur(fournisseur))
                {
                    MessageBox.Show("Fournisseur modifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerFournisseurs();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Ajout d'un nouveau fournisseur
                if (fournisseurController.AjouterFournisseur(fournisseur))
                {
                    MessageBox.Show("Fournisseur ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerFournisseurs();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvFournisseurs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvFournisseurs.Rows[e.RowIndex];
            int id = Convert.ToInt32(row.Cells["Id_Fournisseur"].Value);
            var fournisseur = fournisseurController.GetById(id);

            if (e.ColumnIndex == dgvFournisseurs.Columns["Modifier"].Index)
            {
                if (fournisseur != null)
                {
                    fournisseurSelectionne = fournisseur;
                    RemplirChamps(fournisseur);
                    btnAjouter.Text = "MODIFIER FOURNISSEUR";
                }
            }
            else if (e.ColumnIndex == dgvFournisseurs.Columns["Supprimer"].Index)
            {
                var confirmation = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce fournisseur ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmation == DialogResult.Yes && fournisseurController.SupprimerFournisseur(id))
                {
                    MessageBox.Show("Fournisseur supprimé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerFournisseurs();
                    if (fournisseurSelectionne != null && fournisseurSelectionne.Id_Fournisseur == id)
                    {
                        ViderChamps();
                    }
                }
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var terme = txtRecherche.Text.Trim();
            var fournisseurs = fournisseurController.GetAll();
            var termeMinuscules = terme.ToLower();

            if (!string.IsNullOrEmpty(terme))
            {
                fournisseurs = fournisseurs.Where(f =>
                    (!string.IsNullOrEmpty(f.Nom_Fournisseur) && f.Nom_Fournisseur.ToLower().Contains(termeMinuscules)) ||
                    (!string.IsNullOrEmpty(f.Adresse) && f.Adresse.ToLower().Contains(termeMinuscules)) ||
                    (!string.IsNullOrEmpty(f.Telephone) && f.Telephone.Contains(terme)) || // ici je suppose que la casse importe peu
                    (!string.IsNullOrEmpty(f.Email) && f.Email.ToLower().Contains(termeMinuscules)))
                    .ToList();
            }

            dgvFournisseurs.DataSource = fournisseurs;
        }

        private void RemplirChamps(Fournisseur fournisseur)
        {
            txtNom.Text = fournisseur.Nom_Fournisseur;
            txtAdresse.Text = fournisseur.Adresse;
            txtTelephone.Text = fournisseur.Telephone;
            txtEmail.Text = fournisseur.Email ?? "";
        }

        private void ViderChamps()
        {
            txtNom.Text = "";
            txtAdresse.Text = "";
            txtTelephone.Text = "";
            txtEmail.Text = "";
            fournisseurSelectionne = null;
            btnAjouter.Text = "AJOUTER FOURNISSEUR";
        }

        private bool EstNomValide(string nom)
        {
            return !string.IsNullOrWhiteSpace(nom) &&
                   nom == nom.ToUpper() &&
                   nom.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        private bool EstNumeroTelephoneValide(string tel)
        {
            return !string.IsNullOrWhiteSpace(tel) &&
                   tel.Length == 10 &&
                   long.TryParse(tel, out _);
        }

        private bool EstEmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void txtNom_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = char.ToUpper(e.KeyChar);
        }

        private void FormAjoutFournisseur_Resize(object sender, EventArgs e)
        {
            // Ajustement automatique de la hauteur du DataGridView
            if (dgvFournisseurs != null && dgvFournisseurs.Parent != null)
            {
                dgvFournisseurs.Height = dgvFournisseurs.Parent.Height;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblNom_Click(object sender, EventArgs e)
        {

        }
    }
}