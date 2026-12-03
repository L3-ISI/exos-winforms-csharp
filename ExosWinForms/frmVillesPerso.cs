using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExosWinForms
{
    public partial class frmVillesPerso : Form
    {
        public frmVillesPerso()
        {
            InitializeComponent();
        }

        private void lblNouvelle_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            txtVille.Text = txtVille.Text.Trim();
            if (!string.IsNullOrEmpty(txtVille.Text))
            {
                lstVilles.Items.Add(txtVille.Text);
                txtVille.Clear();
                txtVille.Focus();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (lstVilles.SelectedIndex >= 0)
            {
                lstVilles.Items.RemoveAt(lstVilles.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ville à supprimer.", "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            

        }
    }
}
