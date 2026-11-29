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
        btnAjouter = new Button();
        btnSupprimer = new Button();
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
        lblNouvelle.Text = "Entrez une nouvelle ville :";
        // 
        // Ajouter
        // 
        btnAjouter.BackColor = SystemColors.ControlLight;
        btnAjouter.Location = new Point(426, 209);
        btnAjouter.Name = "btnAjouter";
        btnAjouter.Size = new Size(143, 34);
        btnAjouter.TabIndex = 3;
        btnAjouter.Text = "&Ajouter";
        btnAjouter.UseVisualStyleBackColor = false;
        btnAjouter.Click += btnAjouter_Click;
        // 
        // btnSupprimer
        // 
        btnSupprimer.BackColor = SystemColors.ControlLight;
        btnSupprimer.Location = new Point(426, 271);
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.Size = new Size(143, 34);
        btnSupprimer.TabIndex = 4;
        btnSupprimer.Text = "&Supprimer";
        btnSupprimer.UseVisualStyleBackColor = false;
        btnSupprimer.Click += btnSupprimer_Click;
        // 
        // frmVilles
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(714, 667);
        Controls.Add(btnSupprimer);
        Controls.Add(btnAjouter);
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
    private Button btnAjouter;
    private Button btnSupprimer;

}
