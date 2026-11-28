namespace ExosWinForms;

partial class frmFiche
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
        chkNom = new CheckBox();
        txtNom = new TextBox();
        chkPrenom = new CheckBox();
        txtPrenom = new TextBox();
        chkDateNaiss = new CheckBox();
        txtDateNaiss = new TextBox();
        chkLieuNaiss = new CheckBox();
        chkTel = new CheckBox();
        txtLieuNaiss = new TextBox();
        txtTel = new TextBox();
        txtResultat = new TextBox();
        SuspendLayout();
        // 
        // chkNom
        // 
        chkNom.AutoSize = true;
        chkNom.Location = new Point(21, 27);
        chkNom.Name = "chkNom";
        chkNom.Size = new Size(53, 19);
        chkNom.TabIndex = 0;
        chkNom.Text = "Nom";
        chkNom.UseVisualStyleBackColor = true;
        chkNom.CheckedChanged += Actualiser;
        // 
        // txtNom
        // 
        txtNom.Location = new Point(191, 23);
        txtNom.Name = "txtNom";
        txtNom.Size = new Size(140, 23);
        txtNom.TabIndex = 1;
        txtNom.TextChanged += this.Actualiser;
        // 
        // chkPrenom
        // 
        chkPrenom.AutoSize = true;
        chkPrenom.Location = new Point(21, 76);
        chkPrenom.Name = "chkPrenom";
        chkPrenom.Size = new Size(68, 19);
        chkPrenom.TabIndex = 0;
        chkPrenom.Text = "Prenom";
        chkPrenom.UseVisualStyleBackColor = true;
        chkPrenom.CheckedChanged += Actualiser;
        // 
        // txtPrenom
        // 
        txtPrenom.Location = new Point(191, 72);
        txtPrenom.Name = "txtPrenom";
        txtPrenom.Size = new Size(140, 23);
        txtPrenom.TabIndex = 1;
        txtPrenom.TextChanged += this.Actualiser;
        // 
        // chkDateNaiss
        // 
        chkDateNaiss.AutoSize = true;
        chkDateNaiss.Location = new Point(21, 128);
        chkDateNaiss.Name = "chkDateNaiss";
        chkDateNaiss.Size = new Size(122, 19);
        chkDateNaiss.TabIndex = 0;
        chkDateNaiss.Text = "Date de Naissance";
        chkDateNaiss.UseVisualStyleBackColor = true;
        chkDateNaiss.CheckedChanged += Actualiser;
        // 
        // txtDateNaiss
        // 
        txtDateNaiss.Location = new Point(191, 124);
        txtDateNaiss.Name = "txtDateNaiss";
        txtDateNaiss.Size = new Size(140, 23);
        txtDateNaiss.TabIndex = 1;
        txtDateNaiss.TextChanged += this.Actualiser;
        // 
        // chkLieuNaiss
        // 
        chkLieuNaiss.AutoSize = true;
        chkLieuNaiss.Location = new Point(21, 186);
        chkLieuNaiss.Name = "chkLieuNaiss";
        chkLieuNaiss.Size = new Size(120, 19);
        chkLieuNaiss.TabIndex = 0;
        chkLieuNaiss.Text = "Lieu de Naissance";
        chkLieuNaiss.UseVisualStyleBackColor = true;
        chkLieuNaiss.CheckedChanged += Actualiser;
        // 
        // chkTel
        // 
        chkTel.AutoSize = true;
        chkTel.Location = new Point(21, 244);
        chkTel.Name = "chkTel";
        chkTel.Size = new Size(41, 19);
        chkTel.TabIndex = 0;
        chkTel.Text = "Tél";
        chkTel.UseVisualStyleBackColor = true;
        chkTel.CheckedChanged += Actualiser;
        // 
        // txtLieuNaiss
        // 
        txtLieuNaiss.Location = new Point(191, 184);
        txtLieuNaiss.Name = "txtLieuNaiss";
        txtLieuNaiss.Size = new Size(140, 23);
        txtLieuNaiss.TabIndex = 1;
        txtLieuNaiss.TextChanged += this.Actualiser;
        // 
        // txtTel
        // 
        txtTel.Location = new Point(191, 240);
        txtTel.Name = "txtTel";
        txtTel.Size = new Size(140, 23);
        txtTel.TabIndex = 1;
        txtTel.TextChanged += Actualiser;
        // 
        // txtResultat
        // 
        txtResultat.Location = new Point(21, 284);
        txtResultat.Multiline = true;
        txtResultat.Name = "txtResultat";
        txtResultat.ReadOnly = true;
        txtResultat.ScrollBars = ScrollBars.Vertical;
        txtResultat.Size = new Size(264, 104);
        txtResultat.TabIndex = 2;
        // 
        // frmFiche
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 400);
        Controls.Add(txtResultat);
        Controls.Add(txtTel);
        Controls.Add(txtLieuNaiss);
        Controls.Add(txtDateNaiss);
        Controls.Add(txtPrenom);
        Controls.Add(txtNom);
        Controls.Add(chkTel);
        Controls.Add(chkLieuNaiss);
        Controls.Add(chkDateNaiss);
        Controls.Add(chkPrenom);
        Controls.Add(chkNom);
        Name = "frmFiche";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Fiche";
        Load += frmFiche_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private CheckBox chkNom;
    private TextBox txtNom;
    private CheckBox chkPrenom;
    private TextBox txtPrenom;
    private CheckBox chkDateNaiss;
    private TextBox txtDateNaiss;
    private CheckBox chkTel;
    private TextBox txtTel;
    private CheckBox chkLieuNaiss;
    private TextBox txtLieuNaiss;
    private TextBox txtResultat;
}
