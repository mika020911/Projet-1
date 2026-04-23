using MagasinVetementsApp.Controllers;
using MagasinVetementsApp.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MagasinVetementsApp.Views
{
    public partial class FormAjoutClient : Form
    {
        private ClientController clientController = new ClientController();
        private Client clientSelectionne = null;

        public FormAjoutClient()
        {
            InitializeComponent();
            this.BackColor = Color.White;
        }

        private void FormAjoutClient_Load(object sender, EventArgs e)
        {
            ConfigurerDataGridView();
            ChargerClients();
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
                    label.ForeColor = Color.FromArgb(64, 64, 64);
                }
                else if (ctrl is TextBox textBox)
                {
                    textBox.Font = new Font("Segoe UI", 9.75F);
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.FromArgb(64, 64, 64);
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.Height = 28;
                }
            }

            // Style des boutons principaux
            btnAjouter.BackColor = Color.FromArgb(0, 122, 204);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAjouter.Height = 32;

            btnRechercher.BackColor = Color.FromArgb(0, 122, 204);
            btnRechercher.ForeColor = Color.White;
            btnRechercher.FlatStyle = FlatStyle.Flat;
            btnRechercher.FlatAppearance.BorderSize = 0;
            btnRechercher.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnRechercher.Height = 32;

            // Style du DataGridView
            dgvClients.BackgroundColor = Color.White;
            dgvClients.BorderStyle = BorderStyle.None;
            dgvClients.EnableHeadersVisualStyles = false;

            // Style des en-têtes
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvClients.ColumnHeadersHeight = 30;

            // Style des cellules
            dgvClients.DefaultCellStyle.BackColor = Color.White;
            dgvClients.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvClients.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dgvClients.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);

            dgvClients.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvClients.RowHeadersVisible = false;
            dgvClients.RowTemplate.Height = 28;
            dgvClients.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void ConfigurerDataGridView()
        {
            dgvClients.AutoGenerateColumns = false;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.Columns.Clear();

            // Colonnes de données
            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_Client",
                HeaderText = "ID",
                DataPropertyName = "Id_Client",
                Visible = false
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nom",
                HeaderText = "Nom",
                DataPropertyName = "Nom",
                Width = 120
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Prenom",
                HeaderText = "Prénom",
                DataPropertyName = "Prenom",
                Width = 120
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telephone",
                HeaderText = "Téléphone",
                DataPropertyName = "Telephone",
                Width = 120
            });

            dgvClients.Columns.Add(new DataGridViewTextBoxColumn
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
            dgvClients.Columns.Add(btnModifier);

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
            dgvClients.Columns.Add(btnSupprimer);
        }

        private void ChargerClients()
        {
            var clients = clientController.GetAll();
            dgvClients.DataSource = clients;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!EstNomValide(txtNom.Text))
            {
                MessageBox.Show("Le nom doit être en lettres majuscules.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!EstNumeroTelephoneValide(txtTelephone.Text))
            {
                MessageBox.Show("Le numéro doit contenir exactement 10 chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !EstEmailValide(txtEmail.Text))
            {
                MessageBox.Show("L'email doit être valide (ex: nom@gmail.com).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var client = new Client
            {
                Nom = txtNom.Text.Trim().ToUpper(),
                Prenom = txtPrenom.Text.Trim(),
                Telephone = txtTelephone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
            };

            if (clientSelectionne != null)
            {
                // Mise à jour du client existant
                client.Id_Client = clientSelectionne.Id_Client;
                if (clientController.ModifierClient(client))
                {
                    MessageBox.Show("Client modifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerClients();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Ajout d'un nouveau client
                if (clientController.AjouterClient(client))
                {
                    MessageBox.Show("Client ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerClients();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvClients.Rows[e.RowIndex];
            int id = Convert.ToInt32(row.Cells["Id_Client"].Value);
            var client = clientController.GetById(id);

            if (e.ColumnIndex == dgvClients.Columns["Modifier"].Index)
            {
                if (client != null)
                {
                    clientSelectionne = client;
                    RemplirChamps(client);
                    btnAjouter.Text = "MODIFIER CLIENT";
                }
            }
            else if (e.ColumnIndex == dgvClients.Columns["Supprimer"].Index)
            {
                var confirmation = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce client ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmation == DialogResult.Yes && clientController.SupprimerClient(id))
                {
                    MessageBox.Show("Client supprimé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerClients();
                    if (clientSelectionne != null && clientSelectionne.Id_Client == id)
                    {
                        ViderChamps();
                    }
                }
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            var terme = txtRecherche.Text.Trim();
            var clients = clientController.GetAll();

            if (!string.IsNullOrEmpty(terme))
            {
                clients = clients.Where(c =>
                    (!string.IsNullOrEmpty(c.Nom) && c.Nom.ToLower().Contains(terme)) ||
                    (!string.IsNullOrEmpty(c.Prenom) && c.Prenom.ToLower().Contains(terme)) ||
                    (!string.IsNullOrEmpty(c.Telephone) && c.Telephone.Contains(terme)) ||
                    (!string.IsNullOrEmpty(c.Email) && c.Email.ToLower().Contains(terme)))
                    .ToList();
            }

            dgvClients.DataSource = clients;
        }

        private void RemplirChamps(Client client)
        {
            txtNom.Text = client.Nom;
            txtPrenom.Text = client.Prenom;
            txtTelephone.Text = client.Telephone;
            txtEmail.Text = client.Email ?? "";
        }

        private void ViderChamps()
        {
            txtNom.Text = "";
            txtPrenom.Text = "";
            txtTelephone.Text = "";
            txtEmail.Text = "";
            clientSelectionne = null;
            btnAjouter.Text = "AJOUTER CLIENT";
        }

        private bool EstNomValide(string nom)
        {
            return !string.IsNullOrWhiteSpace(nom) &&
                   nom == nom.ToUpper() &&
                   nom.All(char.IsLetter);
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
            return Regex.IsMatch(email, @"^[^@\s]+@gmail\.com$");
        }

        private void txtNom_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = char.ToUpper(e.KeyChar);
        }

        private void FormAjoutClient_Resize(object sender, EventArgs e)
        {
            if (dgvClients != null && dgvClients.Parent != null)
            {
                dgvClients.Height = dgvClients.Parent.Height;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Ne rien faire
        }
    }
}