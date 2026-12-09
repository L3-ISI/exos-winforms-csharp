namespace ExosWinForms
{
    partial class frmBienvenue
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
            lblConsigne = new Label();
            txtNomPrenom = new TextBox();
            txtMessage = new TextBox();
            btnCliquez = new Button();
            btnFin = new Button();
            SuspendLayout();
            // 
            // lblConsigne
            // 
            lblConsigne.AutoSize = true;
            lblConsigne.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConsigne.Location = new Point(22, 44);
            lblConsigne.Name = "lblConsigne";
            lblConsigne.Size = new Size(256, 21);
            lblConsigne.TabIndex = 0;
            lblConsigne.Text = "Entrer votre nom et prénom SVP";
            // 
            // txtNomPrenom
            // 
            txtNomPrenom.Location = new Point(22, 99);
            txtNomPrenom.Name = "txtNomPrenom";
            txtNomPrenom.Size = new Size(256, 23);
            txtNomPrenom.TabIndex = 1;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(154, 160);
            txtMessage.Name = "txtMessage";
            txtMessage.ReadOnly = true;
            txtMessage.Size = new Size(245, 23);
            txtMessage.TabIndex = 1;
            txtMessage.Visible = false;
            // 
            // btnCliquez
            // 
            btnCliquez.Location = new Point(67, 279);
            btnCliquez.Name = "btnCliquez";
            btnCliquez.Size = new Size(94, 44);
            btnCliquez.TabIndex = 2;
            btnCliquez.Text = "Cliquez";
            btnCliquez.UseVisualStyleBackColor = true;
            btnCliquez.Click += btnCliquez_Click;
            // 
            // btnFin
            // 
            btnFin.Location = new Point(273, 279);
            btnFin.Name = "btnFin";
            btnFin.Size = new Size(94, 44);
            btnFin.TabIndex = 2;
            btnFin.Text = "Fin";
            btnFin.UseVisualStyleBackColor = true;
            btnFin.Click += btnFin_Click;

            // 
            // frmBienvenue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnFin);
            Controls.Add(btnCliquez);
            Controls.Add(txtMessage);
            Controls.Add(txtNomPrenom);
            Controls.Add(lblConsigne);
            Name = "frmBienvenue";
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            Text = "Tp1 - Saisie d'un texte";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblConsigne;
        private TextBox txtNomPrenom;
        private TextBox txtMessage;
        private Button btnCliquez;
        private Button btnFin;
    }
}