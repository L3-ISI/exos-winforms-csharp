using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExosWinForms
{
    public partial class frmCouleurs : Form
    {
        public frmCouleurs()
        {
            InitializeComponent();
        }
        private void Couleur_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbRouge.Checked)
            {
                BackColor = Color.Red;
            }
            else if (rdbVert.Checked)
            {
                BackColor = Color.Green;
            }
            else if (rdbBleu.Checked)
            {
                BackColor = Color.Blue;
            }
        }
    }
}
