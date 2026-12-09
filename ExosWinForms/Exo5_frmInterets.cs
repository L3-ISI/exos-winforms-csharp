using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExosWinForms
{
    public partial class Exo5_frmInterets : Form
    {
        public Exo5_frmInterets()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            double capital, taux, duree;
            // TryParse renvoie false si le texte n'est pas un nombre
            if (!double.TryParse(txtCapital.Text, out capital) ||
                !double.TryParse(txtTaux.Text, out taux) ||
                !double.TryParse(txtDuree.Text, out duree))
            {
                MessageBox.Show("Saisissez des nombres valides.");
                return;
            }
            double t = taux / 100.0;   // 5,5 % devient 0,055
                                       // intérêts composés, capitalisation journalière
            double montant = capital * Math.Pow(1 + t / 365.0, 365.0 * duree);
            txtMontant.Text = montant.ToString();
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            txtCapital.Clear();
            txtTaux.Clear();
            txtDuree.Clear();
            txtMontant.Clear();
            txtCapital.Focus();   // remet le curseur dans Capital
        }

        private void btnAide_Click(object sender, EventArgs e)
        {
            new frmAide().ShowDialog();
        }

        private void btnFin_Click(object sender, EventArgs e)
        {
            Close();   // et non Application.Exit(), pour revenir au menu
        }
    
    }
}
