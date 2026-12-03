namespace ExosWinForms;

partial class frmMenu
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitre = new Label();
        btnExo1Perso = new Button();
        btnExo2 = new Button();
        btnExo3 = new Button();
        btnQuitter = new Button();
        SuspendLayout();
        // 
        // lblTitre
        // 
        lblTitre.AutoSize = true;
        lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitre.Location = new Point(60, 20);
        lblTitre.Name = "lblTitre";
        lblTitre.Size = new Size(240, 25);
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Exercices Windows Forms";
        // 
        // btnExo1Perso
        // 
        btnExo1Perso.Location = new Point(60, 70);
        btnExo1Perso.Name = "btnExo1Perso";
        btnExo1Perso.Size = new Size(260, 35);
        btnExo1Perso.TabIndex = 1;
        btnExo1Perso.Text = "Exo &1 (perso): ListBox (villes)";
        btnExo1Perso.UseVisualStyleBackColor = true;
        btnExo1Perso.Click += btnExo1Perso_Click;
        // 
        // btnExo2
        // 
        btnExo2.Location = new Point(60, 115);
        btnExo2.Name = "btnExo2";
        btnExo2.Size = new Size(260, 35);
        btnExo2.TabIndex = 2;
        btnExo2.Text = "Exo &2 : ComboBox";
        btnExo2.UseVisualStyleBackColor = true;
        btnExo2.Click += btnExo2_Click;
        // 
        // btnExo3
        // 
        btnExo3.Location = new Point(60, 160);
        btnExo3.Name = "btnExo3";
        btnExo3.Size = new Size(260, 35);
        btnExo3.TabIndex = 3;
        btnExo3.Text = "Exo &3 : cases à cocher";
        btnExo3.UseVisualStyleBackColor = true;
        btnExo3.Click += btnExo3_Click;
        // 
        // btnQuitter
        // 
        btnQuitter.Location = new Point(60, 220);
        btnQuitter.Name = "btnQuitter";
        btnQuitter.Size = new Size(260, 35);
        btnQuitter.TabIndex = 4;
        btnQuitter.Text = "&Quitter";
        btnQuitter.UseVisualStyleBackColor = true;
        btnQuitter.Click += btnQuitter_Click;
        // 
        // frmMenu
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 285);
        Controls.Add(lblTitre);
        Controls.Add(btnExo1Perso);
        Controls.Add(btnExo2);
        Controls.Add(btnExo3);
        Controls.Add(btnQuitter);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "frmMenu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Menu des exercices";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitre;
    private Button btnExo1Perso;
    private Button btnExo2;
    private Button btnExo3;
    private Button btnQuitter;
}
