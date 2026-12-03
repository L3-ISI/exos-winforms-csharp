namespace ExosWinForms
{
    partial class frmVillesPerso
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
            lstVilles = new ListBox();
            lblNouvelle = new Label();
            txtVille = new TextBox();
            btnAjouter = new Button();
            btnSupprimer = new Button();
            SuspendLayout();
            // 
            // lstVilles
            // 
            lstVilles.FormattingEnabled = true;
            lstVilles.Items.AddRange(new object[] { "Rome", "Berlin ", "Londres", "Bruxelles " });
            lstVilles.Location = new Point(12, 71);
            lstVilles.Name = "lstVilles";
            lstVilles.Size = new Size(165, 229);
            lstVilles.TabIndex = 0;
            // 
            // lblNouvelle
            // 
            lblNouvelle.AutoSize = true;
            lblNouvelle.Location = new Point(207, 71);
            lblNouvelle.Name = "lblNouvelle";
            lblNouvelle.Size = new Size(137, 15);
            lblNouvelle.TabIndex = 1;
            lblNouvelle.Text = "Entrez une nouvelle ville:";
            lblNouvelle.Click += lblNouvelle_Click;
            // 
            // txtVille
            // 
            txtVille.Location = new Point(207, 111);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(137, 23);
            txtVille.TabIndex = 2;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(225, 175);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(94, 23);
            btnAjouter.TabIndex = 3;
            btnAjouter.Text = "&Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(225, 240);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(94, 23);
            btnSupprimer.TabIndex = 4;
            btnSupprimer.Text = "&Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // frmVillesPerso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(txtVille);
            Controls.Add(lblNouvelle);
            Controls.Add(lstVilles);
            Name = "frmVillesPerso";
            Text = "Villes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstVilles;
        private Label lblNouvelle;
        private TextBox txtVille;
        private Button btnAjouter;
        private Button btnSupprimer;
    }
}