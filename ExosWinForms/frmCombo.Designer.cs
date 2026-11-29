namespace ExosWinForms;

partial class frmCombo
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
        lblVilles = new Label();
        cmbVilles = new ComboBox();
        btnAjouter = new Button();
        btnSupprimer = new Button();
        btnToutSupprimer = new Button();
        btnQuitter = new Button();
        SuspendLayout();
        //
        // lblVilles
        //
        lblVilles.AutoSize = true;
        lblVilles.Location = new Point(30, 25);
        lblVilles.Name = "lblVilles";
        lblVilles.Size = new Size(38, 15);
        lblVilles.TabIndex = 0;
        lblVilles.Text = "Villes";
        //
        // cmbVilles
        //
        cmbVilles.DropDownStyle = ComboBoxStyle.DropDown;
        cmbVilles.FormattingEnabled = true;
        cmbVilles.Items.AddRange(new object[] { "Berlin", "Rome", "Londres", "Bruxelles" });
        cmbVilles.Location = new Point(30, 45);
        cmbVilles.Name = "cmbVilles";
        cmbVilles.Size = new Size(320, 23);
        cmbVilles.TabIndex = 1;
        //
        // btnAjouter
        //
        btnAjouter.Location = new Point(30, 95);
        btnAjouter.Name = "btnAjouter";
        btnAjouter.Size = new Size(150, 35);
        btnAjouter.TabIndex = 2;
        btnAjouter.Text = "&Ajouter";
        btnAjouter.UseVisualStyleBackColor = true;
        btnAjouter.Click += btnAjouter_Click;
        //
        // btnSupprimer
        //
        btnSupprimer.Location = new Point(200, 95);
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.Size = new Size(150, 35);
        btnSupprimer.TabIndex = 3;
        btnSupprimer.Text = "&Supprimer";
        btnSupprimer.UseVisualStyleBackColor = true;
        btnSupprimer.Click += btnSupprimer_Click;
        //
        // btnToutSupprimer
        //
        btnToutSupprimer.Location = new Point(30, 145);
        btnToutSupprimer.Name = "btnToutSupprimer";
        btnToutSupprimer.Size = new Size(150, 35);
        btnToutSupprimer.TabIndex = 4;
        btnToutSupprimer.Text = "&Tout Supprimer";
        btnToutSupprimer.UseVisualStyleBackColor = true;
        btnToutSupprimer.Click += btnToutSupprimer_Click;
        //
        // btnQuitter
        //
        btnQuitter.Location = new Point(200, 145);
        btnQuitter.Name = "btnQuitter";
        btnQuitter.Size = new Size(150, 35);
        btnQuitter.TabIndex = 5;
        btnQuitter.Text = "&Quitter";
        btnQuitter.UseVisualStyleBackColor = true;
        btnQuitter.Click += btnQuitter_Click;
        //
        // frmCombo
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(390, 210);
        Controls.Add(btnQuitter);
        Controls.Add(btnToutSupprimer);
        Controls.Add(btnSupprimer);
        Controls.Add(btnAjouter);
        Controls.Add(cmbVilles);
        Controls.Add(lblVilles);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "frmCombo";
        StartPosition = FormStartPosition.CenterParent;
        Text = "ComboBox";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblVilles;
    private ComboBox cmbVilles;
    private Button btnAjouter;
    private Button btnSupprimer;
    private Button btnToutSupprimer;
    private Button btnQuitter;
}
