namespace ExosWinForms
{
    partial class frmAide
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
            txtAide = new TextBox();
            SuspendLayout();
            // 
            // txtAide
            // 
            txtAide.Dock = DockStyle.Fill;
            txtAide.Location = new Point(0, 0);
            txtAide.Multiline = true;
            txtAide.Name = "txtAide";
            txtAide.ReadOnly = true;
            txtAide.ScrollBars = ScrollBars.Vertical;
            txtAide.Size = new Size(800, 450);
            txtAide.TabIndex = 0;
            txtAide.TextChanged += txtAide_TextChanged;
            // 
            // frmAide
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtAide);
            Name = "frmAide";
            Text = "Aide  sur Tp2";
            Load += frAide_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAide;
    }
}