namespace ExosWinForms
{
    partial class Exo5_frmInterets
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCapital = new Label();
            txtCapital = new TextBox();
            txtTaux = new TextBox();
            txtDuree = new TextBox();
            txtMontant = new TextBox();
            lblTaux = new Label();
            lblMontant = new Label();
            lblDuree = new Label();
            btnCalculer = new Button();
            btnFin = new Button();
            btnInit = new Button();
            btnAide = new Button();
            SuspendLayout();
            // 
            // lblCapital
            // 
            lblCapital.AutoSize = true;
            lblCapital.Location = new Point(24, 47);
            lblCapital.Name = "lblCapital";
            lblCapital.Size = new Size(44, 15);
            lblCapital.TabIndex = 0;
            lblCapital.Text = "Capital";
            lblCapital.Click += label1_Click;
            // 
            // txtCapital
            // 
            txtCapital.Location = new Point(156, 39);
            txtCapital.Name = "txtCapital";
            txtCapital.Size = new Size(100, 23);
            txtCapital.TabIndex = 1;
            // 
            // txtTaux
            // 
            txtTaux.Location = new Point(156, 111);
            txtTaux.Name = "txtTaux";
            txtTaux.Size = new Size(100, 23);
            txtTaux.TabIndex = 2;
            txtTaux.TextChanged += textBox1_TextChanged;
            // 
            // txtDuree
            // 
            txtDuree.Location = new Point(156, 179);
            txtDuree.Name = "txtDuree";
            txtDuree.Size = new Size(100, 23);
            txtDuree.TabIndex = 3;
            // 
            // txtMontant
            // 
            txtMontant.Location = new Point(156, 243);
            txtMontant.Name = "txtMontant";
            txtMontant.ReadOnly = true;
            txtMontant.Size = new Size(100, 23);
            txtMontant.TabIndex = 4;
            // 
            // lblTaux
            // 
            lblTaux.AutoSize = true;
            lblTaux.Location = new Point(37, 114);
            lblTaux.Name = "lblTaux";
            lblTaux.Size = new Size(31, 15);
            lblTaux.TabIndex = 5;
            lblTaux.Text = "Taux";
            // 
            // lblMontant
            // 
            lblMontant.AutoSize = true;
            lblMontant.Location = new Point(12, 251);
            lblMontant.Name = "lblMontant";
            lblMontant.Size = new Size(95, 15);
            lblMontant.TabIndex = 6;
            lblMontant.Text = "Montant Calculé";
            // 
            // lblDuree
            // 
            lblDuree.AutoSize = true;
            lblDuree.Location = new Point(24, 187);
            lblDuree.Name = "lblDuree";
            lblDuree.Size = new Size(38, 15);
            lblDuree.TabIndex = 7;
            lblDuree.Text = "Durée";
            // 
            // btnCalculer
            // 
            btnCalculer.Location = new Point(291, 39);
            btnCalculer.Name = "btnCalculer";
            btnCalculer.Size = new Size(91, 27);
            btnCalculer.TabIndex = 8;
            btnCalculer.Text = "Calculer";
            btnCalculer.UseVisualStyleBackColor = true;
            btnCalculer.Click += btnCalculer_Click;
            // 
            // btnFin
            // 
            btnFin.Location = new Point(291, 107);
            btnFin.Name = "btnFin";
            btnFin.Size = new Size(91, 27);
            btnFin.TabIndex = 9;
            btnFin.Text = "Fin";
            btnFin.UseVisualStyleBackColor = true;
            // 
            // btnInit
            // 
            btnInit.Location = new Point(291, 179);
            btnInit.Name = "btnInit";
            btnInit.Size = new Size(91, 27);
            btnInit.TabIndex = 10;
            btnInit.Text = "Initialisation";
            btnInit.UseVisualStyleBackColor = true;
            // 
            // btnAide
            // 
            btnAide.Location = new Point(291, 239);
            btnAide.Name = "btnAide";
            btnAide.Size = new Size(91, 27);
            btnAide.TabIndex = 11;
            btnAide.Text = "Aide";
            btnAide.UseVisualStyleBackColor = true;
            // 
            // Exo5_frmInterets
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAide);
            Controls.Add(btnInit);
            Controls.Add(btnFin);
            Controls.Add(btnCalculer);
            Controls.Add(lblDuree);
            Controls.Add(lblMontant);
            Controls.Add(lblTaux);
            Controls.Add(txtMontant);
            Controls.Add(txtDuree);
            Controls.Add(txtTaux);
            Controls.Add(txtCapital);
            Controls.Add(lblCapital);
            Name = "Exo5_frmInterets";
            Text = "Exo5_frmInterets";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCapital;
        private TextBox txtCapital;
        private TextBox txtTaux;
        private TextBox txtDuree;
        private TextBox txtMontant;
        private Label lblTaux;
        private Label lblMontant;
        private Label lblDuree;
        private Button btnCalculer;
        private Button btnFin;
        private Button btnInit;
        private Button btnAide;
    }
}