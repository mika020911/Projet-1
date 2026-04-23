using iTextSharp.text;
using iTextSharp.text.pdf;
using MagasinVetementsApp.Controllers;
using MagasinVetementsApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using Font = System.Drawing.Font; 
using iTextFont = iTextSharp.text.Font; 
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Drawing;

namespace WindowsFormsApp1.Views
{
    public partial class FormVente : Form
    {
        private VenteController venteController = new VenteController();
        private ClientController clientController = new ClientController();
        private ProduitController produitController = new ProduitController();
        private Client clientSelectionne;
        private Dictionary<int, bool> lignesEnEdition = new Dictionary<int, bool>();

        public FormVente()
        {
            InitializeComponent();

            // Configurer le redimensionnement automatique des colonnes
            dgvVentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentesClient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.WindowState = FormWindowState.Maximized;
            StyliserControles();
            SetupDataGridView();
            ChargerToutesLesVentes();
            ConfigurerDgvVentesClient();
            dgvVentesClient.Visible = false;
            btnFacture.Visible = false;
            btnEnvoyerEmail.Visible = false;
            lblClient.Visible = false;

            dgvVentes.CellValueChanged += dgvVentes_CellValueChanged;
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
            btnRechercher.BackColor = Color.FromArgb(0, 122, 204);
            btnRechercher.ForeColor = Color.White;
            btnRechercher.FlatStyle = FlatStyle.Flat;
            btnRechercher.FlatAppearance.BorderSize = 0;
            btnRechercher.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnRechercher.Height = 32;

            btnFacture.BackColor = Color.FromArgb(0, 122, 204);
            btnFacture.ForeColor = Color.White;
            btnFacture.FlatStyle = FlatStyle.Flat;
            btnFacture.FlatAppearance.BorderSize = 0;
            btnFacture.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            btnEnvoyerEmail.BackColor = Color.FromArgb(0, 122, 204);
            btnEnvoyerEmail.ForeColor = Color.White;
            btnEnvoyerEmail.FlatStyle = FlatStyle.Flat;
            btnEnvoyerEmail.FlatAppearance.BorderSize = 0;
            btnEnvoyerEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            // Style des DataGridView
            StyliserDataGridView(dgvVentes);
            StyliserDataGridView(dgvVentesClient);

            // Style des labels
            lblRecherche.ForeColor = Color.FromArgb(64, 64, 64);
            lblClient.ForeColor = Color.FromArgb(64, 64, 64);
        }

        private void StyliserDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 30;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 230, 230);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 28;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
        }

        private void SetupDataGridView()
        {
            dgvVentes.AutoGenerateColumns = false;
            dgvVentes.Columns.Clear();

            // Colonnes en lecture seule
            dgvVentes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id_Vente",
                HeaderText = "ID Vente",
                ReadOnly = true
            });

            dgvVentes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Date_Vente",
                HeaderText = "Date",
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvVentes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NomClient",
                HeaderText = "Client",
                ReadOnly = true
            });

            dgvVentes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NomProduit",
                HeaderText = "Produit",
                ReadOnly = true
            });

            // Colonnes modifiables
            DataGridViewTextBoxColumn colQuantite = new DataGridViewTextBoxColumn();
            colQuantite.Name = "colQuantite";
            colQuantite.DataPropertyName = "Quantite";
            colQuantite.HeaderText = "Quantité";
            colQuantite.ReadOnly = false;
            dgvVentes.Columns.Add(colQuantite);

            DataGridViewTextBoxColumn colPrix = new DataGridViewTextBoxColumn();
            colPrix.Name = "colPrix";
            colPrix.DataPropertyName = "Prix_Vente";
            colPrix.HeaderText = "Prix Unitaire";
            colPrix.ReadOnly = false;
            dgvVentes.Columns.Add(colPrix);

            // Bouton Modifier
            DataGridViewButtonColumn btnModifier = new DataGridViewButtonColumn();
            btnModifier.Name = "Modifier";
            btnModifier.HeaderText = "";
            btnModifier.Text = "Modifier";
            btnModifier.UseColumnTextForButtonValue = true;
            btnModifier.DefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            btnModifier.DefaultCellStyle.ForeColor = Color.White;
            dgvVentes.Columns.Add(btnModifier);

            // Bouton Supprimer
            DataGridViewButtonColumn btnSupprimer = new DataGridViewButtonColumn();
            btnSupprimer.Name = "Supprimer";
            btnSupprimer.HeaderText = "";
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseColumnTextForButtonValue = true;
            btnSupprimer.DefaultCellStyle.BackColor = Color.FromArgb(220, 53, 69);
            btnSupprimer.DefaultCellStyle.ForeColor = Color.White;
            dgvVentes.Columns.Add(btnSupprimer);

            // Bouton Valider (initialement caché)
            DataGridViewButtonColumn btnValider = new DataGridViewButtonColumn();
            btnValider.Name = "Valider";
            btnValider.HeaderText = "";
            btnValider.Text = "Valider";
            btnValider.UseColumnTextForButtonValue = true;
            btnValider.Visible = false;
            btnValider.DefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
            btnValider.DefaultCellStyle.ForeColor = Color.White;
            dgvVentes.Columns.Add(btnValider);

            // Bouton Annuler (initialement caché)
            DataGridViewButtonColumn btnAnnuler = new DataGridViewButtonColumn();
            btnAnnuler.Name = "Annuler";
            btnAnnuler.HeaderText = "";
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseColumnTextForButtonValue = true;
            btnAnnuler.Visible = false;
            btnAnnuler.DefaultCellStyle.BackColor = Color.FromArgb(108, 117, 125);
            btnAnnuler.DefaultCellStyle.ForeColor = Color.White;
            dgvVentes.Columns.Add(btnAnnuler);
        }

        private void ConfigurerDgvVentesClient()
        {
            dgvVentesClient.AutoGenerateColumns = false;
            dgvVentesClient.Columns.Clear();

            dgvVentesClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Date_Vente",
                HeaderText = "Date",
                ReadOnly = true
            });

            dgvVentesClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NomProduit",
                HeaderText = "Produit",
                ReadOnly = true
            });

            dgvVentesClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantite",
                HeaderText = "Quantité",
                ReadOnly = true
            });

            dgvVentesClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prix_Vente",
                HeaderText = "Prix Unitaire",
                ReadOnly = true
            });

            dgvVentesClient.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Total",
                HeaderText = "Total",
                ReadOnly = true
            });
        }

        private void ChargerToutesLesVentes()
        {
            List<Vente> ventes = venteController.GetAllVentesAvecDetails();
            dgvVentes.DataSource = new BindingList<Vente>(ventes);

            lignesEnEdition.Clear();
            foreach (var vente in ventes)
            {
                lignesEnEdition[vente.Id_Vente] = false;
            }

            dgvVentes.Columns["Valider"].Visible = false;
            dgvVentes.Columns["Annuler"].Visible = false;
            dgvVentes.Columns["Modifier"].Visible = true;
            dgvVentes.Columns["Supprimer"].Visible = true;
        }

        private void ActiverEditionLigne(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvVentes.Rows.Count) return;

            var row = dgvVentes.Rows[rowIndex];
            var vente = row.DataBoundItem as Vente;
            if (vente == null) return;

            lignesEnEdition[vente.Id_Vente] = true;

            row.Cells["colQuantite"].ReadOnly = false;
            row.Cells["colPrix"].ReadOnly = false;

            dgvVentes.Columns["Valider"].Visible = true;
            dgvVentes.Columns["Annuler"].Visible = true;
            dgvVentes.Columns["Modifier"].Visible = false;
            dgvVentes.Columns["Supprimer"].Visible = false;
        }

        private void DesactiverEditionLigne(int rowIndex, bool annulerModifications = true)
        {
            if (rowIndex < 0 || rowIndex >= dgvVentes.Rows.Count) return;

            var row = dgvVentes.Rows[rowIndex];
            var vente = row.DataBoundItem as Vente;
            if (vente == null) return;

            lignesEnEdition[vente.Id_Vente] = false;

            row.Cells["colQuantite"].ReadOnly = false;
            row.Cells["colPrix"].ReadOnly = false;

            dgvVentes.Columns["Modifier"].Visible = true;
            dgvVentes.Columns["Supprimer"].Visible = true;
            dgvVentes.Columns["Valider"].Visible = false;
            dgvVentes.Columns["Annuler"].Visible = false;

            if (annulerModifications)
            {
                dgvVentes.CancelEdit();
                ChargerToutesLesVentes();
            }
        }

        private void dgvVentes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvVentes.Columns[e.ColumnIndex].Name == "Modifier")
            {
                ActiverEditionLigne(e.RowIndex);
            }
            else if (dgvVentes.Columns[e.ColumnIndex].Name == "Valider")
            {
                ValiderModification(e.RowIndex);
            }
            else if (dgvVentes.Columns[e.ColumnIndex].Name == "Annuler")
            {
                DesactiverEditionLigne(e.RowIndex, true);
            }
            else if (dgvVentes.Columns[e.ColumnIndex].Name == "Supprimer")
            {
                Vente vente = dgvVentes.Rows[e.RowIndex].DataBoundItem as Vente;
                if (vente != null)
                {
                    SupprimerVente(vente.Id_Vente);
                }
            }
        }

        private void dgvVentes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvVentes.Columns[e.ColumnIndex].Name == "colQuantite")
            {
                var row = dgvVentes.Rows[e.RowIndex];
                var vente = row.DataBoundItem as Vente;
                if (vente == null) return;

                Produit produit = produitController.GetById(vente.Id_Produit);
                if (produit != null)
                {
                    vente.Prix_Vente = produit.Prix_Unitaire * vente.Quantite;
                    dgvVentes.RefreshEdit();
                }
            }
        }

        private void ValiderModification(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvVentes.Rows.Count) return;

            var row = dgvVentes.Rows[rowIndex];
            var nouvelleVente = row.DataBoundItem as Vente;
            if (nouvelleVente == null) return;

            try
            {
                Vente venteOriginale = venteController.GetVenteOriginale(nouvelleVente.Id_Vente);
                if (venteOriginale == null)
                {
                    MessageBox.Show("Impossible de récupérer les données originales de la vente.");
                    return;
                }

                int deltaQuantite = venteOriginale.Quantite - nouvelleVente.Quantite;

                if (deltaQuantite < 0)
                {
                    Produit produit = produitController.GetById(nouvelleVente.Id_Produit);
                    if (produit == null)
                    {
                        MessageBox.Show("Produit introuvable!");
                        return;
                    }

                    int quantiteManquante = Math.Abs(deltaQuantite);
                    if (quantiteManquante > produit.Stock)
                    {
                        MessageBox.Show($"Stock insuffisant! Il ne reste que {produit.Stock} unité(s) disponible(s).");
                        return;
                    }
                }

                if (!produitController.AjusterStock(nouvelleVente.Id_Produit, deltaQuantite))
                {
                    MessageBox.Show("Erreur lors de l'ajustement du stock.");
                    return;
                }

                if (venteController.ModifierVente(nouvelleVente))
                {
                    MessageBox.Show("Modifications enregistrées avec succès!");
                    DesactiverEditionLigne(rowIndex, false);
                    ChargerToutesLesVentes();
                }
                else
                {
                    produitController.AjusterStock(nouvelleVente.Id_Produit, -deltaQuantite);
                    MessageBox.Show("Erreur lors de l'enregistrement des modifications.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}");
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {

            string recherche = txtRechercheClient.Text.Trim();
            if (string.IsNullOrEmpty(recherche))
            {
                MessageBox.Show("Veuillez entrer un nom de client.");
                return;
            }

            string Normalize(string s) => s?.Trim().ToLowerInvariant() ?? "";

            string rechercheNorm = Normalize(txtRechercheClient.Text);
            List<Client> clients = clientController.GetAll()
                .Where(c =>
    Normalize(c.Nom).Contains(rechercheNorm) ||
    Normalize(c.Prenom).Contains(rechercheNorm))
                .ToList();

            if (clients.Count == 0)
            {
                MessageBox.Show("Aucun client trouvé.");
                return;
            }

            clientSelectionne = clients.First();
            AfficherVentesClient(clientSelectionne.Id_Client);
        }

        private void AfficherVentesClient(int idClient)
        {
            List<Vente> ventesClient = venteController.GetVentesParClient(idClient);

            DataTable table = new DataTable();
            table.Columns.Add("Date_Vente", typeof(string));
            table.Columns.Add("NomProduit", typeof(string));
            table.Columns.Add("Quantite", typeof(int));
            table.Columns.Add("Prix_Vente", typeof(string));
            table.Columns.Add("Total", typeof(string));

            foreach (var vente in ventesClient)
            {
                table.Rows.Add(
                    vente.Date_Vente.ToString("dd/MM/yyyy"),
                    vente.NomProduit,
                    vente.Quantite,
                    vente.Prix_Vente.ToString("N2"),
                    (vente.Quantite * vente.Prix_Vente).ToString("N2")
                );
            }

            dgvVentesClient.DataSource = table;
            dgvVentesClient.Visible = true;
            btnFacture.Visible = true;
            btnEnvoyerEmail.Visible = true;
            lblClient.Text = $"Ventes de : {clientSelectionne.Prenom} {clientSelectionne.Nom}";
            lblClient.Visible = true;
        }

        private void btnFacture_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Aucun client sélectionné.");
                return;
            }
            GenererFacture();
        }

        private void GenererFacture()
        {
            if (dgvVentesClient.Rows.Count == 0)
            {
                MessageBox.Show("Aucune vente à facturer.");
                return;
            }

            try
            {
                Document document = new Document(PageSize.A4);
                string fileName = $"Facture_{clientSelectionne.Nom}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                // Correction des polices iTextSharp
                var baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                var fontNormal = new iTextSharp.text.Font(baseFont, 12);
                var fontTitre = new iTextSharp.text.Font(baseFont, 18);

                Paragraph title = new Paragraph("FACTURE", fontTitre);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);

                document.Add(new Paragraph($"\nDate de facturation : {DateTime.Now:dd/MM/yyyy}", fontNormal));
                document.Add(new Paragraph($"\nNom du Client : {clientSelectionne.Prenom} {clientSelectionne.Nom}", fontNormal));
                document.Add(new Paragraph($"Téléphone : {clientSelectionne.Telephone ?? "Non renseigné"}\n", fontNormal));

                PdfPTable table = new PdfPTable(4);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 3, 1, 2, 2 });

                table.AddCell(new PdfPCell(new Phrase("Produit", fontNormal)));
                table.AddCell(new PdfPCell(new Phrase("Quantité", fontNormal)));
                table.AddCell(new PdfPCell(new Phrase("Prix Unitaire", fontNormal)));
                table.AddCell(new PdfPCell(new Phrase("Total", fontNormal)));

                decimal totalGeneral = 0;
                DataTable dataTable = (DataTable)dgvVentesClient.DataSource;

                foreach (DataRow row in dataTable.Rows)
                {
                    string produit = row["NomProduit"].ToString();
                    string quantite = row["Quantite"].ToString();
                    string prix = row["Prix_Vente"].ToString();
                    string total = row["Total"].ToString();

                    table.AddCell(new Phrase(produit, fontNormal));
                    table.AddCell(new Phrase(quantite, fontNormal));
                    table.AddCell(new Phrase(prix + " Ar", fontNormal));
                    table.AddCell(new Phrase(total + " Ar", fontNormal));

                    if (decimal.TryParse(total, out decimal totalValue))
                    {
                        totalGeneral += totalValue;
                    }
                }

                document.Add(table);
                document.Add(new Paragraph($"\nTotal : {totalGeneral.ToString("N2")} Ar", fontNormal));
                document.Add(new Paragraph($"\nArrêté par la présente facture à la somme de {NumberToWords((int)totalGeneral)} ariary.", fontNormal));

                document.Close();
                MessageBox.Show($"Facture générée avec succès!\nEmplacement: {filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération de la facture: {ex.Message}");
            }
        }

        private string NumberToWords(int number)
        {
            if (number == 0)
                return "zéro";

            if (number < 0)
                return "moins " + NumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 1000000) > 0)
            {
                words += NumberToWords(number / 1000000) + " million ";
                number %= 1000000;
            }

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " mille ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " cent ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += " ";

                var units = new[] { "zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf" };
                var tens = new[] { "zéro", "dix", "vingt", "trente", "quarante", "cinquante", "soixante", "soixante-dix", "quatre-vingt", "quatre-vingt-dix" };

                if (number < 20)
                    words += units[number];
                else
                {
                    words += tens[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + units[number % 10];
                }
            }

            return words.Trim();
        }

        private void SupprimerVente(int idVente)
        {
            if (MessageBox.Show("Confirmez-vous la suppression de cette vente ?",
                "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Vente vente = venteController.GetById(idVente);
                if (vente == null)
                {
                    MessageBox.Show("Vente introuvable.");
                    return;
                }

                if (venteController.SupprimerVente(idVente))
                {
                    produitController.AjusterStock(vente.Id_Produit, vente.Quantite);
                    ChargerToutesLesVentes();
                    MessageBox.Show("Vente supprimée avec succès. Stock réajusté.");
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression.");
                }
            }
        }

        private void btnEnvoyerEmail_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Aucun client sélectionné.");
                return;
            }

            if (string.IsNullOrWhiteSpace(clientSelectionne.Email))
            {
                MessageBox.Show("Ce client n'a pas d'email enregistré.");
                return;
            }

            if (!EstEmailValide(clientSelectionne.Email))
            {
                MessageBox.Show("L'email du client n'est pas valide.");
                return;
            }

            try
            {
                byte[] pdfBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    Document document = new Document(PageSize.A4);
                    PdfWriter writer = PdfWriter.GetInstance(document, ms);
                    document.Open();

                    var baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    var fontNormal = new iTextSharp.text.Font(baseFont, 12);
                    var fontTitre = new iTextSharp.text.Font(baseFont, 18);

                    Paragraph title = new Paragraph("FACTURE", fontTitre);
                    title.Alignment = Element.ALIGN_CENTER;
                    document.Add(title);

                    document.Add(new Paragraph($"\nDate de facturation : {DateTime.Now:dd/MM/yyyy}", fontNormal));
                    document.Add(new Paragraph($"\nNom du Client : {clientSelectionne.Prenom} {clientSelectionne.Nom}", fontNormal));
                    document.Add(new Paragraph($"Téléphone : {clientSelectionne.Telephone ?? "Non renseigné"}\n", fontNormal));

                    PdfPTable table = new PdfPTable(4);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 3, 1, 2, 2 });

                    table.AddCell(new PdfPCell(new Phrase("Produit", fontNormal)));
                    table.AddCell(new PdfPCell(new Phrase("Quantité", fontNormal)));
                    table.AddCell(new PdfPCell(new Phrase("Prix Unitaire", fontNormal)));
                    table.AddCell(new PdfPCell(new Phrase("Total", fontNormal)));

                    decimal totalGeneral = 0;
                    DataTable dataTable = (DataTable)dgvVentesClient.DataSource;

                    foreach (DataRow row in dataTable.Rows)
                    {
                        string produit = row["NomProduit"].ToString();
                        string quantite = row["Quantite"].ToString();
                        string prix = row["Prix_Vente"].ToString();
                        string total = row["Total"].ToString();

                        table.AddCell(produit);
                        table.AddCell(quantite);
                        table.AddCell(prix + " Ar");
                        table.AddCell(total + " Ar");

                        if (decimal.TryParse(total, out decimal totalValue))
                        {
                            totalGeneral += totalValue;
                        }
                    }

                    document.Add(table);
                    document.Add(new Paragraph($"\nTotal : {totalGeneral.ToString("N2")} Ar", fontNormal));
                    document.Add(new Paragraph($"\nArrêté par la présente facture à la somme de {NumberToWords((int)totalGeneral)} ariary.", fontNormal));

                    document.Close();
                    pdfBytes = ms.ToArray();
                }

                EnvoyerEmail(clientSelectionne.Email, "Votre facture", "Veuillez trouver ci-joint votre facture.", pdfBytes, $"Facture_{clientSelectionne.Nom}_{DateTime.Now:yyyyMMdd}.pdf");
                MessageBox.Show("Facture envoyée par email avec succès!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'envoi de l'email: {ex.Message}");
            }
        }

        private void EnvoyerEmail(string destinataire, string sujet, string corps, byte[] pieceJointe, string nomFichier)
        {
            try
            {
                var message = new MailMessage();
                message.From = new MailAddress("mitiarj05@gmail.com");
                message.To.Add(destinataire);
                message.Subject = sujet;
                message.Body = corps;
                message.IsBodyHtml = false;

                using (var stream = new MemoryStream(pieceJointe))
                {
                    var attachment = new Attachment(stream, nomFichier, "application/pdf");
                    message.Attachments.Add(attachment);

                    using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtpClient.Credentials = new NetworkCredential("mitiarj05@gmail.com", "ijfq jryh qkdi yijm");
                        smtpClient.EnableSsl = true;
                        smtpClient.Send(message);
                    }

                    attachment.Dispose();
                }

                MessageBox.Show("Email envoyé avec succès !");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'envoi de l'email: {ex.Message}\n\nAssurez-vous que :\n1. Vous utilisez un mot de passe d'application\n2. L'email du client est valide\n3. Votre connexion Internet est active");
            }
        }

        private bool EstEmailValide(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }


        public void RafraichirListeVentes()
        {
            ChargerToutesLesVentes();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Ajuster la largeur du panelGauche si nécessaire
            if (panelGauche != null)
            {
                panelGauche.Width = Math.Min(250, this.ClientSize.Width / 5);
            }

            // Ajuster la hauteur des DataGridView
            if (dgvVentes != null && dgvVentesClient != null)
            {
                int hauteurDisponible = this.ClientSize.Height - panelHaut.Height;

                // Répartir l'espace entre les deux DataGridView
                if (dgvVentesClient.Visible)
                {
                    dgvVentes.Height = (int)(hauteurDisponible * 0.6);
                    dgvVentesClient.Height = (int)(hauteurDisponible * 0.4);
                }
                else
                {
                    dgvVentes.Height = hauteurDisponible;
                }
            }

            // Forcer la mise à jour des colonnes
            if (dgvVentes != null)
            {
                dgvVentes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            if (dgvVentesClient != null)
            {
                dgvVentesClient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


    }
}