namespace ExosWinForms;

public partial class frmCombo : Form
{
    public frmCombo()
    {
        InitializeComponent();
    }

    private void btnAjouter_Click(object sender, EventArgs e)
    {
        string ville = cmbVilles.Text.Trim();

        if (ville == "")
        {
            MessageBox.Show("Saisissez le nom d'une ville.");
            return;
        }

        if (cmbVilles.Items.Contains(ville))
        {
            MessageBox.Show(ville + " est deja dans la liste.");
            return;
        }

        cmbVilles.Items.Add(ville);
        cmbVilles.Text = "";
        cmbVilles.Focus();
    }

    private void btnSupprimer_Click(object sender, EventArgs e)
    {
        if (cmbVilles.SelectedIndex >= 0)
        {
            cmbVilles.Items.RemoveAt(cmbVilles.SelectedIndex);
            cmbVilles.Text = "";
        }
        else
        {
            MessageBox.Show("Selectionnez d'abord une ville dans la liste.");
        }
    }

    private void btnToutSupprimer_Click(object sender, EventArgs e)
    {
        cmbVilles.Items.Clear();
        cmbVilles.Text = "";
    }

    private void btnQuitter_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
