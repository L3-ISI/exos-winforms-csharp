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
        SuspendLayout();
        // 
        // frmCombo
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 400);
        Name = "frmCombo";
        StartPosition = FormStartPosition.CenterParent;
        Text = "ComboBox";
        ResumeLayout(false);
    }

    #endregion
}
