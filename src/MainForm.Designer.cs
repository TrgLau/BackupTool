using System.Drawing;
using System.Windows.Forms;

namespace BackupTool
{
    partial class MainForm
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

        private void InitializeComponent()
        {   

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            var parametresMenu = new ToolStripMenuItem("Profiles");
            var ouvrirParametresItem = new ToolStripMenuItem(
                "Ouvrir les profils...",
                null,
                (s, e) => ManageProfiles_Click(s, e)
            );
            parametresMenu.DropDownItems.Add(ouvrirParametresItem);

            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.statusLabel = new System.Windows.Forms.Label();
            this.previewBox = new System.Windows.Forms.PictureBox();
            this.gameSelectionComboBox = new System.Windows.Forms.ComboBox();

            this.autoBackupCheckBox = new System.Windows.Forms.CheckBox();
            this.intervalSelector = new System.Windows.Forms.NumericUpDown();

            this.menuStrip.Items.Add(parametresMenu);
            ((System.ComponentModel.ISupportInitialize)(this.previewBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intervalSelector)).BeginInit();
            this.SuspendLayout();

            var fichierMenu = new ToolStripMenuItem("Fichier");
            var sauvegarderItem = new ToolStripMenuItem("Sauvegarder maintenant", null, (s, e) => BackupButton_Click(s, e));
            var ouvrirSourceItem = new ToolStripMenuItem("Ouvrir dossier Save", null, (s, e) => OpenSourceButton_Click(s, e));
            var ouvrirOutputItem = new ToolStripMenuItem("Ouvrir dossier ZIP", null, (s, e) => OpenOutputButton_Click(s, e));
            var quitterItem = new ToolStripMenuItem("Quitter", null, (s, e) => this.Close());

            fichierMenu.DropDownItems.AddRange(new ToolStripItem[] {
                ouvrirSourceItem, ouvrirOutputItem, new ToolStripSeparator(),
                sauvegarderItem, new ToolStripSeparator(), quitterItem
            });

            var optionsMenu = new ToolStripMenuItem("Options");
            var gererJeuxItem = new ToolStripMenuItem("Ajouter un jeu...", null, AddNewGame_Click);
            var raccourciItem = new ToolStripMenuItem("Raccourci clavier...", null, (s, e) => OpenShortcutSettings());

            optionsMenu.DropDownItems.AddRange(new ToolStripItem[] { gererJeuxItem, new ToolStripSeparator(), raccourciItem });

            var aideMenu = new ToolStripMenuItem("Aide");
            var aproposItem = new ToolStripMenuItem("À propos", null, ShowAboutDialog);
            aideMenu.DropDownItems.Add(aproposItem);

            this.menuStrip.Items.AddRange(new ToolStripItem[] { fichierMenu, optionsMenu, aideMenu });

            this.MainMenuStrip = this.menuStrip;

            this.gameSelectionComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.gameSelectionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.gameSelectionComboBox.Location = new System.Drawing.Point(928, 34);
            this.gameSelectionComboBox.Size = new System.Drawing.Size(200, 21);
            this.gameSelectionComboBox.SelectedIndexChanged += new System.EventHandler(this.GameSelectionComboBox_SelectedIndexChanged);

            this.savesList = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colDate = new System.Windows.Forms.ColumnHeader();
            this.colSize = new System.Windows.Forms.ColumnHeader();

            this.savesList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.savesList.Location = new System.Drawing.Point(20, 70);
            this.savesList.Size = new System.Drawing.Size(760, 484);
            this.savesList.View = View.Details;
            this.savesList.FullRowSelect = true;
            this.savesList.GridLines = true;
            this.savesList.MultiSelect = true;
            this.savesList.LabelEdit = true;

       
            this.colName.Text = "Nom";
            this.colName.Width = 510;
            this.colName.TextAlign = HorizontalAlignment.Left;

            this.colDate.Text = "Date";
            this.colDate.Width = 140;
            this.colDate.TextAlign = HorizontalAlignment.Right; 

            this.colSize.Text = "Taille";
            this.colSize.Width = 105;
            this.colSize.TextAlign = HorizontalAlignment.Right; 

            this.savesList.Columns.AddRange(new ColumnHeader[] {
                this.colName, this.colDate, this.colSize
            });

    
            this.savesList.SelectedIndexChanged += new System.EventHandler(this.SavesList_SelectedIndexChanged);
            this.savesList.DoubleClick += new System.EventHandler(this.SavesList_DoubleClick);
            this.savesList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SavesList_KeyDown);
            this.savesList.ColumnClick += new ColumnClickEventHandler(this.SavesList_ColumnClick);
            this.savesList.AfterLabelEdit += new System.Windows.Forms.LabelEditEventHandler(this.SavesList_AfterLabelEdit);

            this.statusLabel.Dock = DockStyle.Bottom;
            this.statusLabel.Size = new System.Drawing.Size(1150, 35);
            this.statusLabel.Text = "Prêt.";
            this.statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.previewBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            this.previewBox.BorderStyle = BorderStyle.FixedSingle;
            this.previewBox.Location = new System.Drawing.Point(800, 70);
            this.previewBox.Size = new System.Drawing.Size(328, 484);
            this.previewBox.SizeMode = PictureBoxSizeMode.Zoom;
            this.previewBox.Cursor = Cursors.Hand;
            this.previewBox.Click += new System.EventHandler(this.PreviewBox_Click);

            this.autoBackupCheckBox.Text = "Sauvegarde auto";
            this.autoBackupCheckBox.Location = new System.Drawing.Point(20, 40);
            this.autoBackupCheckBox.Size = new System.Drawing.Size(130, 24);
            this.autoBackupCheckBox.CheckedChanged += new System.EventHandler(this.AutoBackupCheckBox_CheckedChanged);

            this.intervalSelector.Location = new System.Drawing.Point(160, 40);
            this.intervalSelector.Size = new System.Drawing.Size(60, 24);
            this.intervalSelector.Minimum = 1;
            this.intervalSelector.Maximum = 120;
            this.intervalSelector.Value = 5;
            this.intervalSelector.ValueChanged += new System.EventHandler(this.IntervalSelector_ValueChanged);

            this.ClientSize = new System.Drawing.Size(1150, 600);
            this.Controls.Add(this.autoBackupCheckBox);
            this.Controls.Add(this.intervalSelector);
            this.Controls.Add(this.gameSelectionComboBox);
            this.Controls.Add(this.previewBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.savesList);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1150, 600);
            this.Text = "Outil de Sauvegarde";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);

            ((System.ComponentModel.ISupportInitialize)(this.previewBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intervalSelector)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            
            renameTimer = new System.Windows.Forms.Timer();
            renameTimer.Interval = SystemInformation.DoubleClickTime;
            renameTimer.Tick += (s, e) =>
            {
                renameTimer.Stop();
                if (awaitingRename && savesList.SelectedItems.Count == 1)
                {
                    savesList.SelectedItems[0].BeginEdit();
                }
                awaitingRename = false;
            };
        }

        private MenuStrip menuStrip;
        private System.Windows.Forms.ListView savesList;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.ColumnHeader colSize;
        private Label statusLabel;
        private PictureBox previewBox;
        private ComboBox gameSelectionComboBox;
        private CheckBox autoBackupCheckBox;
        private NumericUpDown intervalSelector;
    }
}
