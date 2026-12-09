using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExosWinForms
{
    public partial class frmBienvenue : Form
    {
        public frmBienvenue()
        {
            InitializeComponent();
        }
        private void btnCliquez_Click(object sender, EventArgs e)
        {
            if (txtNomPrenom.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez saisir votre nom et prénom.");
                return;
            }
            txtMessage.Text= "Bienvenue " + txtNomPrenom.Text;
            txtMessage.Visible = true;
            lblConsigne.Visible = false;
            txtNomPrenom.Visible = false;
            btnCliquez.Enabled = false;
        }
        private void btnFin_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
