namespace ExosWinForms;

partial class frmVilles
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
        lstVilles = new ListBox();
        txtVille = new TextBox();
        lblNouvelle = new Label();
        Ajouter = new Button();
        Supprimer = new Button();
        SuspendLayout();
        // 
        // lstVilles
        // 
        lstVilles.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lstVilles.FormattingEnabled = true;
        lstVilles.Items.AddRange(new object[] { "Rome", "Berlin", "Londres", "Bruxelles" });
        lstVilles.Location = new Point(74, 70);
        lstVilles.Name = "lstVilles";
        lstVilles.Size = new Size(222, 404);
        lstVilles.TabIndex = 0;
        // 
        // txtVille
        // 
        txtVille.Location = new Point(355, 130);
        txtVille.Name = "txtVille";
        txtVille.Size = new Size(286, 31);
        txtVille.TabIndex = 1;
        txtVille.TextChanged += textBox1_TextChanged;
        // 
        // lblNouvelle
        // 
        lblNouvelle.AutoSize = true;
        lblNouvelle.Location = new Point(384, 88);
        lblNouvelle.Name = "lblNouvelle";
        lblNouvelle.Size = new Size(200, 25);
        lblNouvelle.TabIndex = 2;
        lblNouvelle.Text = "Entrez une nouvelle ville";
        // 
        // Ajouter
        // 
        Ajouter.BackColor = SystemColors.ControlLight;
        Ajouter.Location = new Point(426, 209);
        Ajouter.Name = "Ajouter";
        Ajouter.Size = new Size(143, 34);
        Ajouter.TabIndex = 3;
        Ajouter.Text = "&Ajouter";
        Ajouter.UseVisualStyleBackColor = false;
        Ajouter.Click += btnAjouter_Click;
        // 
        // Supprimer
        // 
        Supprimer.BackColor = SystemColors.ControlLight;
        Supprimer.Location = new Point(426, 271);
        Supprimer.Name = "Supprimer";
        Supprimer.Size = new Size(143, 34);
        Supprimer.TabIndex = 4;
        Supprimer.Text = "&Supprimer";
        Supprimer.UseVisualStyleBackColor = false;
        Supprimer.Click += btnSupprimer_Click;
        // 
        // frmVilles
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(714, 667);
        Controls.Add(Supprimer);
        Controls.Add(Ajouter);
        Controls.Add(lblNouvelle);
        Controls.Add(txtVille);
        Controls.Add(lstVilles);
        Margin = new Padding(4, 5, 4, 5);
        Name = "frmVilles";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Villes";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ListBox lstVilles;
    private TextBox txtVille;
    private Label lblNouvelle;
    private Button Ajouter;
    private Button Supprimer;
}
