using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExosWinForms
{
    public partial class frmAide : Form
    {
        public frmAide()
        {
            InitializeComponent();
        }

        private void txtAide_TextChanged(object sender, EventArgs e)
        {

        }

        private void frAide_Load(object sender, EventArgs e)
        {
            // Load s'exécute à l'ouverture de la fenêtre, avant qu'elle s'affiche
            txtAide.Text = "Calcul d'un montant avec intérêts :" + Environment.NewLine +
                           "    - Saisir un capital" + Environment.NewLine +
                           "    - Saisir un taux" + Environment.NewLine +
                           "    - Saisir une durée en année" + Environment.NewLine +
                           Environment.NewLine +
                           "Résultat = montant à rembourser avec les intérêts";
        }
    }
}
