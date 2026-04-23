using MagasinVetementsApp.Controllers;
using MagasinVetementsApp.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1.Views
{
    public partial class FormCommande : Form
    {
        private CommandeController commandeController = new CommandeController();
        private ProduitController produitController = new ProduitController();
        private FournisseurController fournisseurController = new FournisseurController();
        private ClientController clientController = new ClientController();
        private VenteController venteController = new VenteController();
        private enum ModeCommande { Client, Fournisseur }
        private ModeCommande modeActuel = ModeCommande.Client;
        private Produit produitTemporaire;
        private Produit produitSelectionneClient;

        public FormCommande()
        {
            InitializeComponent();
            StyliserControles();

            // Configurer le redimensionnement automatique des colonnes
            dgvCommandesFournisseurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduitsClient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configuration supplémentaire du datePicker
            datePickerCommande.Value = DateTime.Now;
            datePickerCommande.MaxDate = DateTime.Now;
            datePickerCommande.MinDate = new DateTime(2020, 1, 1);
            datePickerCommande.Visible = true;

            SetupControls();
            ChargerClients();
            ChargerFournisseurs();
            ChargerProduitsDisponibles();
            AfficherMode(modeActuel);
            dgvCommandesFournisseurs.Visible = false;
            ActualiserEtatBoutonClient();
            ConfigurerDgvProduitsClient();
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
            btnCommandeClient.BackColor = Color.FromArgb(0, 122, 204);
            btnCommandeClient.ForeColor = Color.White;
            btnCommandeClient.FlatStyle = FlatStyle.Flat;
            btnCommandeClient.FlatAppearance.BorderSize = 0;
            btnCommandeClient.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCommandeClient.Height = 32;

            btnCommandeFournisseur.BackColor = Color.FromArgb(0, 122, 204);
            btnCommandeFournisseur.ForeColor = Color.White;
            btnCommandeFournisseur.FlatStyle = FlatStyle.Flat;
            btnCommandeFournisseur.FlatAppearance.BorderSize = 0;
            btnCommandeFournisseur.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCommandeFournisseur.Height = 32;

            btnAjouterProduit.BackColor = Color.FromArgb(0, 122, 204);
            btnAjouterProduit.ForeColor = Color.White;
            btnAjouterProduit.FlatStyle = FlatStyle.Flat;
            btnAjouterProduit.FlatAppearance.BorderSize = 0;
            btnAjouterProduit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAjouterProduit.Height = 32;

            btnValiderCommande.BackColor = Color.FromArgb(0, 122, 204);
            btnValiderCommande.ForeColor = Color.White;
            btnValiderCommande.FlatStyle = FlatStyle.Flat;
            btnValiderCommande.FlatAppearance.BorderSize = 0;
            btnValiderCommande.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnValiderCommande.Height = 32;

            // Style des DataGridView
            dgvProduitsClient.BackgroundColor = Color.White;
            dgvProduitsClient.BorderStyle = BorderStyle.None;
            dgvProduitsClient.EnableHeadersVisualStyles = false;
            dgvProduitsClient.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvProduitsClient.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProduitsClient.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvProduitsClient.ColumnHeadersHeight = 30;
            dgvProduitsClient.DefaultCellStyle.BackColor = Color.White;
            dgvProduitsClient.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvProduitsClient.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvProduitsClient.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dgvProduitsClient.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgvProduitsClient.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvProduitsClient.RowHeadersVisible = false;
            dgvProduitsClient.RowTemplate.Height = 28;
            dgvProduitsClient.GridColor = Color.FromArgb(230, 230, 230);

            dgvCommandesFournisseurs.BackgroundColor = Color.White;
            dgvCommandesFournisseurs.BorderStyle = BorderStyle.None;
            dgvCommandesFournisseurs.EnableHeadersVisualStyles = false;
            dgvCommandesFournisseurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvCommandesFournisseurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCommandesFournisseurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvCommandesFournisseurs.ColumnHeadersHeight = 30;
            dgvCommandesFournisseurs.DefaultCellStyle.BackColor = Color.White;
            dgvCommandesFournisseurs.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvCommandesFournisseurs.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvCommandesFournisseurs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dgvCommandesFournisseurs.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgvCommandesFournisseurs.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvCommandesFournisseurs.RowHeadersVisible = false;
            dgvCommandesFournisseurs.RowTemplate.Height = 28;
            dgvCommandesFournisseurs.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void ConfigurerDgvProduitsClient()
        {
            dgvProduitsClient.AutoGenerateColumns = false;
            dgvProduitsClient.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduitsClient.MultiSelect = false;
            dgvProduitsClient.ReadOnly = true;
            dgvProduitsClient.AllowUserToAddRows = false;
            dgvProduitsClient.AllowUserToDeleteRows = false;
            dgvProduitsClient.RowHeadersVisible = false;

            dgvProduitsClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id_Produit",
                HeaderText = "ID",
                DataPropertyName = "Id_Produit",
                Width = 50,
                Visible = false
            });

            dgvProduitsClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nom",
                HeaderText = "Nom du produit",
                DataPropertyName = "Nom",
                Width = 180
            });

            dgvProduitsClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Prix_Unitaire",
                HeaderText = "Prix unitaire",
                DataPropertyName = "Prix_Unitaire",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvProduitsClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                HeaderText = "Stock",
                DataPropertyName = "Stock",
                Width = 60
            });

            dgvProduitsClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categorie",
                HeaderText = "Catégorie",
                DataPropertyName = "Categorie",
                Width = 100
            });
        }

        private void ComboFiltreCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {
            AfficherCommandesFournisseursFiltrees();
        }

        private void AfficherCommandesFournisseursFiltrees()
        {
            var commandes = commandeController.GetCommandesFournisseurs();
            var produits = produitController.GetAll();
            var fournisseurs = fournisseurController.GetAll();

            string categorieSelectionnee = comboFiltreCategorie.SelectedItem?.ToString() ?? "Toutes catégories";

            var listeFiltree = commandes
                .Join(produits, c => c.Id_Produit, p => p.Id_Produit, (c, p) => new { Commande = c, Produit = p })
                .Join(fournisseurs, cp => cp.Commande.Id_Fournisseur, f => f.Id_Fournisseur, (cp, f) => new { cp.Commande, cp.Produit, Fournisseur = f })
                .Where(x => categorieSelectionnee == "Toutes catégories" || x.Produit.Categorie == categorieSelectionnee)
                .Select(x => new
                {
                    ID = x.Commande.Id_Commande,
                    Produit = x.Produit.Nom,
                    Categorie = x.Produit.Categorie,
                    Fournisseur = x.Fournisseur.Nom_Fournisseur,
                    Quantite = x.Commande.Quantite,
                    Prix = x.Commande.Prix_Achat,
                    Date = x.Commande.Date_Commande.ToShortDateString(),
                    Statut = x.Commande.Statut
                })
                .ToList();

            dgvCommandesFournisseurs.DataSource = listeFiltree;
        }

        private void TxtRechercheProduitsClient_TextChanged(object sender, EventArgs e)
        {
            AfficherProduitsClientFiltres();
        }

        private void AfficherProduitsClientFiltres()
        {
            var textRecherche = txtRechercheProduitsClient.Text.ToLower();
            string categorieSelectionnee = comboFiltreCategorieClient.SelectedItem?.ToString() ?? "Toutes catégories";

            var produitsFiltres = produitController.GetAll()
                .Where(p => p.Stock > 0 &&
                           (string.IsNullOrEmpty(textRecherche) ||
                            p.Nom.ToLower().Contains(textRecherche) ||
                            p.Description.ToLower().Contains(textRecherche)) &&
                           (categorieSelectionnee == "Toutes catégories" || p.Categorie == categorieSelectionnee))
                .ToList();

            dgvProduitsClient.DataSource = produitsFiltres;
        }

        private void DgvProduitsClient_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && modeActuel == ModeCommande.Client)
            {
                var produit = (Produit)dgvProduitsClient.Rows[e.RowIndex].DataBoundItem;
                produitSelectionneClient = produit;

                lblStockDisponible.Text = $"Stock disponible: {produit.Stock}";
                numericQuantite.Maximum = produit.Stock;
                numericQuantite.Value = 1;
                MettreAJourPrixClient();

                dgvProduitsClient.ClearSelection();
                dgvProduitsClient.Rows[e.RowIndex].Selected = true;
            }
        }

        private void SetupControls()
        {
            VerifierProduitsDisponibles();

            numericQuantite.ValueChanged += numericQuantite_ValueChanged;
            txtRechercheProduitsClient.TextChanged += TxtRechercheProduitsClient_TextChanged;
            dgvProduitsClient.CellClick += DgvProduitsClient_CellClick;
            comboFiltreCategorieClient.SelectedIndexChanged += (s, e) => AfficherProduitsClientFiltres();

            btnCommandeClient.Click += (s, e) =>
            {
                modeActuel = ModeCommande.Client;

                bool produitsDisponibles = VerifierProduitsDisponibles();

                if (!produitsDisponibles)
                {
                    MessageBox.Show("Aucun produit disponible pour la commande client.",
                                   "Information",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                    return;
                }

                AfficherMode(modeActuel);
                ClearSelections();
                dgvCommandesFournisseurs.Visible = false;
            };

            btnCommandeFournisseur.Click += (s, e) =>
            {
                modeActuel = ModeCommande.Fournisseur;
                AfficherMode(modeActuel);
                ClearSelections();
                AfficherCommandesFournisseurs();
                dgvCommandesFournisseurs.Visible = true;
            };

            btnAjouterProduit.Click += BtnAjouterProduit_Click;
            btnValiderCommande.Click += BtnValiderCommande_Click;
            comboFiltreCategorie.SelectedIndexChanged += ComboFiltreCategorie_SelectedIndexChanged;
            dgvCommandesFournisseurs.CellClick += DgvCommandesFournisseurs_CellClick;
        }

        private bool VerifierProduitsDisponibles()
        {
            var produitsDispo = produitController.GetAll().Where(p => p.Stock > 0).ToList();
            btnCommandeClient.Enabled = produitsDispo.Any();
            return produitsDispo.Any();
        }

        private void AfficherMode(ModeCommande mode)
        {
            bool isClientMode = (mode == ModeCommande.Client);
            bool isFournisseurMode = (mode == ModeCommande.Fournisseur);

            lblClient.Visible = comboClient.Visible = isClientMode;
            lblRechercheProduitsClient.Visible = txtRechercheProduitsClient.Visible = isClientMode;
            dgvProduitsClient.Visible = isClientMode;
            lblStockDisponible.Visible = isClientMode;
            comboFiltreCategorieClient.Visible = isClientMode;
            lblFiltreCategorieClient.Visible = isClientMode;

            lblFournisseur.Visible = comboFournisseur.Visible = isFournisseurMode;
            btnAjouterProduit.Visible = txtProduitAjoute.Visible = isFournisseurMode;
            comboFiltreCategorie.Visible = isFournisseurMode;
            lblFiltreCategorie.Visible = isFournisseurMode;
            datePickerCommande.Visible = true;

            numericQuantite.Maximum = isClientMode ? 1000 : 10000;
            txtPrixAchat.ReadOnly = isClientMode;
            txtPrixAchat.BackColor = isClientMode ? Color.LightGray : Color.White;

            lblQuantite.Visible = numericQuantite.Visible = true;
            lblPrixAchat.Visible = txtPrixAchat.Visible = true;
            btnValiderCommande.Visible = true;

            if (isClientMode)
                AfficherProduitsClientFiltres();
            else
                AfficherCommandesFournisseursFiltrees();
        }

        private void ClearSelections()
        {
            txtProduitAjoute.Text = "";
            txtProduitAjoute.Tag = null;
            produitTemporaire = null;
            produitSelectionneClient = null;

            txtRechercheProduitsClient.Text = "";
            if (dgvProduitsClient != null)
                dgvProduitsClient.ClearSelection();

            if (comboClient != null)
                comboClient.SelectedIndex = -1;

            if (comboFournisseur != null)
                comboFournisseur.SelectedIndex = -1;

            if (comboFiltreCategorie != null && comboFiltreCategorie.Items.Count > 0)
                comboFiltreCategorie.SelectedIndex = 0;

            if (comboFiltreCategorieClient != null && comboFiltreCategorieClient.Items.Count > 0)
                comboFiltreCategorieClient.SelectedIndex = 0;

            numericQuantite.Value = 1;
            txtPrixAchat.Text = "";
            lblStockDisponible.Text = "Stock disponible : 0";
        }

        private void ChargerClients()
        {
            var clients = clientController.GetAll();
            comboClient.DataSource = clients;
            comboClient.DisplayMember = "Nom";
            comboClient.ValueMember = "Id_Client";
            comboClient.SelectedIndex = -1;
        }

        private void ChargerFournisseurs()
        {
            var fournisseurs = fournisseurController.GetAll();
            comboFournisseur.DataSource = fournisseurs;
            comboFournisseur.DisplayMember = "Nom_Fournisseur";
            comboFournisseur.ValueMember = "Id_Fournisseur";
            comboFournisseur.SelectedIndex = -1;
        }

        private bool ChargerProduitsDisponibles()
        {
            var produitsDispo = produitController.GetAll().Where(p => p.Stock > 0).ToList();

            btnCommandeClient.Enabled = produitsDispo.Any();

            if (modeActuel == ModeCommande.Client)
            {
                AfficherProduitsClientFiltres();
            }

            return produitsDispo.Any();
        }

        private void BtnAjouterProduit_Click(object sender, EventArgs e)
        {
             FormProduitDetails formProduit = new FormProduitDetails();
            if (formProduit.ShowDialog() == DialogResult.OK)
            {
                produitTemporaire = formProduit.GetProduit();

                if (comboFournisseur.SelectedIndex == -1)
                {
                    MessageBox.Show("Veuillez sélectionner un fournisseur avant d'ajouter un produit.");
                    return;
                }

                produitTemporaire.Id_Fournisseur = (int)comboFournisseur.SelectedValue;
                txtProduitAjoute.Text = produitTemporaire.Nom;
                txtProduitAjoute.Tag = produitTemporaire;
            }
        }

        private void numericQuantite_ValueChanged(object sender, EventArgs e)
        {
            if (modeActuel == ModeCommande.Client && produitSelectionneClient != null)
            {
                if (numericQuantite.Value > produitSelectionneClient.Stock)
                {
                    MessageBox.Show("Quantité demandée supérieure au stock disponible!");
                    numericQuantite.Value = produitSelectionneClient.Stock;
                }
                MettreAJourPrixClient();
            }
        }

        private void MettreAJourPrixClient()
        {
            if (modeActuel == ModeCommande.Client && produitSelectionneClient != null)
            {
                decimal prixTotal = produitSelectionneClient.Prix_Unitaire * numericQuantite.Value;
                txtPrixAchat.Text = prixTotal.ToString("0.00");
            }
        }

        private void BtnValiderCommande_Click(object sender, EventArgs e)
        {
            // Validation de la date pour les commandes fournisseur
            if (modeActuel == ModeCommande.Fournisseur)
            {
                if (datePickerCommande.Value > DateTime.Now)
                {
                    MessageBox.Show("La date de commande ne peut pas être dans le futur.",
                                  "Erreur de date",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                if (datePickerCommande.Value < DateTime.Now.AddYears(-2)) // Exemple: pas plus de 2 ans en arrière
                {
                    MessageBox.Show("La date de commande est trop ancienne.",
                                  "Erreur de date",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }
            }

            var commande = new Commande
            {
                // Utilise toujours la date du picker maintenant
                Date_Commande = datePickerCommande.Value,
                Quantite = (int)numericQuantite.Value,
                Statut = "en attente"
            };

            if (modeActuel == ModeCommande.Client)
            {
                // Validation commande client
                if (produitSelectionneClient == null || comboClient.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner un produit dans le tableau et un client.",
                                  "Champs manquants",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                commande.Id_Produit = produitSelectionneClient.Id_Produit;
                commande.Id_Client = (int)comboClient.SelectedValue;
                commande.Prix_Achat = produitSelectionneClient.Prix_Unitaire * commande.Quantite;

                // Vérification du stock
                if (!produitController.VerifierStockDisponible(produitSelectionneClient.Id_Produit, commande.Quantite))
                {
                    MessageBox.Show($"Stock insuffisant! Il ne reste que {produitSelectionneClient.Stock} unité(s) disponible(s).",
                                  "Stock insuffisant",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                // Enregistrement commande client
                if (commandeController.AjouterCommandeClient(commande))
                {
                    // Mise à jour du stock
                    produitController.AjouterStock(produitSelectionneClient.Id_Produit, -commande.Quantite);

                    // Création de la vente associée
                    var vente = new Vente
                    {
                        Id_Produit = commande.Id_Produit,
                        Id_Client = commande.Id_Client.Value,
                        Date_Vente = datePickerCommande.Value,
                        Quantite = commande.Quantite,
                        Prix_Vente = commande.Prix_Achat
                    };

                    if (!venteController.AjouterVente(vente))
                    {
                        MessageBox.Show("Commande enregistrée mais erreur lors de la création de la vente.",
                                      "Avertissement",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Commande client et vente enregistrées avec succès!",
                                      "Succès",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }

                    // Actualisation de l'interface
                    VerifierProduitsDisponibles();
                    ClearSelections();
                    AfficherProduitsClientFiltres();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'enregistrement de la commande client.",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
            else // Mode Fournisseur
            {
                // Validation commande fournisseur
                if (produitTemporaire == null || comboFournisseur.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez ajouter un produit et sélectionner un fournisseur.",
                                  "Champs manquants",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                // Validation du prix
                if (!decimal.TryParse(txtPrixAchat.Text, out decimal prixAchat) || prixAchat <= 0)
                {
                    MessageBox.Show("Veuillez saisir un prix d'achat valide (supérieur à 0).",
                                  "Prix invalide",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                commande.Prix_Achat = prixAchat;
                commande.Id_Fournisseur = (int)comboFournisseur.SelectedValue;

                // Enregistrement commande fournisseur
                if (commandeController.AjouterCommandeFournisseurAvecProduitTemporaire(commande, produitTemporaire))
                {
                    MessageBox.Show("Commande fournisseur enregistrée avec succès!",
                                  "Succès",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    // Actualisation de l'interface
                    ClearSelections();
                    ChargerProduitsDisponibles();
                    AfficherCommandesFournisseurs();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'enregistrement de la commande fournisseur.",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }

        private void ActualiserEtatBoutonClient()
        {
            var produitsDisponibles = produitController.GetAll().Any(p => p.Stock > 0);
            btnCommandeClient.Enabled = produitsDisponibles;
        }

        private void AfficherCommandesFournisseurs()
        {
            var commandes = commandeController.GetCommandesFournisseurs();
            dgvCommandesFournisseurs.DataSource = null;

            var liste = commandes
                .Select(c => new
                {
                    ID = c.Id_Commande,
                    Produit = produitController.GetAll().FirstOrDefault(p => p.Id_Produit == c.Id_Produit)?.Nom ?? "Inconnu",
                    Categorie = produitController.GetAll().FirstOrDefault(p => p.Id_Produit == c.Id_Produit)?.Categorie ?? "Inconnu",
                    Fournisseur = fournisseurController.GetAll().FirstOrDefault(f => f.Id_Fournisseur == (c.Id_Fournisseur ?? 0))?.Nom_Fournisseur ?? "Inconnu",
                    Quantite = c.Quantite,
                    Prix = c.Prix_Achat,
                    Date = c.Date_Commande.ToShortDateString(),
                    Statut = c.Statut
                })
                .ToList();

            dgvCommandesFournisseurs.DataSource = liste;

            if (dgvCommandesFournisseurs.Columns["Recu"] != null)
                dgvCommandesFournisseurs.Columns.Remove("Recu");
            if (dgvCommandesFournisseurs.Columns["Annuler"] != null)
                dgvCommandesFournisseurs.Columns.Remove("Annuler");

            var btnRecu = new DataGridViewButtonColumn
            {
                Name = "Recu",
                HeaderText = "Marquer Reçu",
                Text = "Reçu",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvCommandesFournisseurs.Columns.Add(btnRecu);

            var btnAnnuler = new DataGridViewButtonColumn
            {
                Name = "Annuler",
                HeaderText = "Annuler",
                Text = "Annuler",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvCommandesFournisseurs.Columns.Add(btnAnnuler);

            dgvCommandesFournisseurs.AutoResizeColumns();
        }

        private void DgvCommandesFournisseurs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var column = dgvCommandesFournisseurs.Columns[e.ColumnIndex];
            int idCommande = (int)dgvCommandesFournisseurs.Rows[e.RowIndex].Cells["ID"].Value;

            if (column.Name == "Recu")
            {
                bool ok = commandeController.MarquerCommandeRecu(idCommande);
                if (ok)
                {
                    MessageBox.Show("Commande marquée comme reçue.");
                    AfficherCommandesFournisseurs();
                    ActualiserEtatBoutonClient();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la mise à jour du statut.");
                }
            }
            else if (column.Name == "Annuler")
            {
                var confirm = MessageBox.Show("Confirmer l'annulation ?", "Attention", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    var commande = commandeController.GetCommandesFournisseurs()
                        .FirstOrDefault(c => c.Id_Commande == idCommande);

                    if (commande != null)
                    {
                        bool commandeSupprimee = commandeController.SupprimerCommande(idCommande);
                        if (commandeSupprimee)
                        {
                            bool produitSupprime = produitController.SupprimerProduit(commande.Id_Produit);
                            MessageBox.Show(produitSupprime
                                ? "Commande annulée et produit supprimé."
                                : "Commande annulée mais produit non supprimé.");

                            AfficherCommandesFournisseurs();
                        }
                        else
                        {
                            MessageBox.Show("Erreur lors de la suppression de la commande.");
                        }
                    }
                }
            }
        }


        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Ajuster la largeur du panel1 (partie gauche) si nécessaire
            if (panel1 != null)
            {
                panel1.Width = Math.Min(400, this.ClientSize.Width / 3);
            }

            // Ajuster la position et taille des autres panels
            if (panel2 != null && panel3 != null)
            {
                int leftPanelWidth = panel1?.Width ?? 0;
                panel2.Left = leftPanelWidth;
                panel2.Width = this.ClientSize.Width - leftPanelWidth;

                panel3.Left = leftPanelWidth;
                panel3.Width = this.ClientSize.Width - leftPanelWidth;
                panel3.Height = this.ClientSize.Height - panel2.Height;
            }

            // Forcer la mise à jour des contrôles
            if (dgvCommandesFournisseurs != null)
            {
                dgvCommandesFournisseurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            if (dgvProduitsClient != null)
            {
                dgvProduitsClient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void comboFiltreCategorieClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ne rien faire
        }

        private void lblFiltreCategorieClient_Click(object sender, EventArgs e)
        {
            // Ne rien faire
        }

        private void lblRechercheProduitsClient_Click(object sender, EventArgs e)
        {
            // Ne rien faire
        }

        private void comboFiltreCategorie_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void datePickerCommande_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvCommandesFournisseurs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}