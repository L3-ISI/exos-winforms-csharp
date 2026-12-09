namespace ExosWinForms
{
    partial class frmCouleurs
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
            rdbRouge = new RadioButton();
            rdbVert = new RadioButton();
            rdbBleu = new RadioButton();
            SuspendLayout();
            // 
            // rdbRouge
            // 
            rdbRouge.AutoSize = true;
            rdbRouge.BackColor = Color.Yellow;
            rdbRouge.Location = new Point(84, 69);
            rdbRouge.Name = "rdbRouge";
            rdbRouge.Size = new Size(59, 19);
            rdbRouge.TabIndex = 0;
            rdbRouge.TabStop = true;
            rdbRouge.Text = "Rouge";
            rdbRouge.UseVisualStyleBackColor = false;
            rdbRouge.CheckedChanged += Couleur_CheckedChanged;
            // 
            // rdbVert
            // 
            rdbVert.AutoCheck = false;
            rdbVert.AutoSize = true;
            rdbVert.BackColor = Color.Yellow;
            rdbVert.Location = new Point(84, 147);
            rdbVert.Name = "rdbVert";
            rdbVert.Size = new Size(45, 19);
            rdbVert.TabIndex = 1;
            rdbVert.TabStop = true;
            rdbVert.Text = "Vert";
            rdbVert.UseVisualStyleBackColor = false;
            rdbVert.CheckedChanged += Couleur_CheckedChanged;
            // 
            // rdbBleu
            // 
            rdbBleu.AutoSize = true;
            rdbBleu.BackColor = Color.Yellow;
            rdbBleu.Location = new Point(84, 234);
            rdbBleu.Name = "rdbBleu";
            rdbBleu.Size = new Size(48, 19);
            rdbBleu.TabIndex = 2;
            rdbBleu.TabStop = true;
            rdbBleu.Text = "Bleu";
            rdbBleu.UseVisualStyleBackColor = false;
            rdbBleu.CheckedChanged += Couleur_CheckedChanged;
            // 
            // frmCouleurs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rdbBleu);
            Controls.Add(rdbVert);
            Controls.Add(rdbRouge);
            Name = "frmCouleurs";
            Text = "frmCouleurs";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdbRouge;
        private RadioButton rdbVert;
        private RadioButton rdbBleu;
    }
}