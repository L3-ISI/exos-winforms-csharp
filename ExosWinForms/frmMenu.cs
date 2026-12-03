namespace ExosWinForms;

// Fenêtre d'accueil : un bouton par exercice.
// ShowDialog() ouvre l'exercice en fenêtre modale : on revient au menu en la fermant.
public partial class frmMenu : Form
{
    public frmMenu()
    {
        InitializeComponent();
    }

    private void btnExo1_Click(object sender, EventArgs e)
    {
        new frmVilles().ShowDialog();
    }
         
    private void btnExo1Perso_Click(object sender, EventArgs e)
    {
        new frmVillesPerso().ShowDialog();
    }

    private void btnExo2_Click(object sender, EventArgs e)
    {
        new frmCombo().ShowDialog();
    }

    private void btnExo3_Click(object sender, EventArgs e)
    {
        new frmFiche().ShowDialog();
    }

    private void btnQuitter_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
