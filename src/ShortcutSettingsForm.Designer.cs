namespace BackupTool
{
    partial class ShortcutSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblCurrent;
        private Label lblNew;
        private TextBox txtCurrentKey;
        private TextBox txtNewKey;
        private Button btnOk;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtCurrentKey = new System.Windows.Forms.TextBox();
            this.txtNewKey = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
           
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(20, 20);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(133, 16);
            this.lblCurrent.TabIndex = 0;
            this.lblCurrent.Text = "Raccourci actuel :";
         
            this.lblNew.AutoSize = true;
            this.lblNew.Location = new System.Drawing.Point(20, 60);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(151, 16);
            this.lblNew.TabIndex = 1;
            this.lblNew.Text = "Nouveau raccourci :";
          
            this.txtCurrentKey.Location = new System.Drawing.Point(180, 17);
            this.txtCurrentKey.Name = "txtCurrentKey";
            this.txtCurrentKey.ReadOnly = true;
            this.txtCurrentKey.Size = new System.Drawing.Size(180, 22);
            this.txtCurrentKey.TabIndex = 2;
   
            this.txtNewKey.Location = new System.Drawing.Point(180, 57);
            this.txtNewKey.Name = "txtNewKey";
            this.txtNewKey.ReadOnly = true;
            this.txtNewKey.Size = new System.Drawing.Size(180, 22);
            this.txtNewKey.TabIndex = 3;
         
            this.btnOk.Location = new System.Drawing.Point(100, 100);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 30);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "Valider";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
      
            this.btnCancel.Location = new System.Drawing.Point(210, 100);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Annuler";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
          
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 150);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtNewKey);
            this.Controls.Add(this.txtCurrentKey);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.lblCurrent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "ShortcutSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuration du raccourci";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ShortcutSettingsForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
