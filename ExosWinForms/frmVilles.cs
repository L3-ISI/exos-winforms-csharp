namespace ExosWinForms;

// Exo 1 : ListBox de villes (Ajouter / Supprimer)
public partial class frmVilles : Form
{
    public frmVilles()
    {
        InitializeComponent();
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {

    }

    private void btnAjouter_Click(object sender, EventArgs e)
    {

        if (txtVille.Text.Trim() != "")
        {
            lstVilles.Items.Add(txtVille.Text.Trim());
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
            MessageBox.Show("Sélectionne d'abord une ville avant de supprimer !");
        }
    }
}
