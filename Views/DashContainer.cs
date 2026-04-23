using MagasinVetementsApp.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagasinVetementsApp.Views
{
    public partial class DashContainer : Form
    {
        private DashboardController controller;

        public DashContainer()
        {
            InitializeComponent();
            controller = new DashboardController();
            
            

        }
        public void ChargerDonnees()
        {
            // Appelle ton controller pour obtenir les données

            int totalProduits = controller.GetNombreProduits();
            /* decimal ventesDuMois = controller.GetVentesDuMois();
             int totalClients = controller.GetNombreClients();
            */
            // Affiche-les dans les labels du formulaire
            labelStock.Text = totalProduits.ToString();
            // lblVentes.Text = ventesDuMois.ToString("C");
            // lblClients.Text = totalClients.ToString();
        }
        public void AfficherStatistiques()
        {
            var stats = controller.GetStats();
            decimal gain = stats.gain;
            decimal depense = stats.depense;
            decimal total = gain + depense;

            if (total == 0)
            {
                circularProgressBar1.Value = 0;
                circularProgressBar1.Text = "0%";
                return;
            }

            int pourcentageGain = (int)((gain * 100) / total);

            circularProgressBar1.Maximum = 100;
            circularProgressBar1.Value = pourcentageGain;
            circularProgressBar1.Text = pourcentageGain + "%";


        }
    }
}
