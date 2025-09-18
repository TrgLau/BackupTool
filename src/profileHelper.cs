using System;
using System.Windows.Forms;

namespace BackupTool
{
    public static class ProfileHelper
    {
        public static bool TrySelectGamePath(string gameName, ref string selectedPath, ref BackupType backupType)
        {
            using (var choiceDialog = new Form
            {
                Width = 400,
                Height = 150,
                Text = "Type de Sauvegarde",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                var label = new Label { Left = 20, Top = 20, Width = 350, Text = $"La sauvegarde pour '{gameName}' concerne :" };
                var btnFolder = new Button { Text = "Un dossier entier", Left = 50, Width = 120, Top = 50, DialogResult = DialogResult.Yes };
                var btnFile = new Button { Text = "Un fichier unique", Left = 200, Width = 120, Top = 50, DialogResult = DialogResult.No };

                choiceDialog.Controls.AddRange(new Control[] { label, btnFolder, btnFile });
                choiceDialog.AcceptButton = btnFolder;

                DialogResult choice = choiceDialog.ShowDialog();
                if (choice == DialogResult.Cancel) return false;

                if (choice == DialogResult.Yes)
                {
                    backupType = BackupType.Directory;
                    using (var dialog = new FolderBrowserDialog { Description = $"Sélectionnez le dossier de sauvegarde pour '{gameName}'", SelectedPath = selectedPath })
                    {
                        if (dialog.ShowDialog() != DialogResult.OK) return false;
                        selectedPath = dialog.SelectedPath;
                    }
                }
                else
                {
                    backupType = BackupType.File;
                    using (var dialog = new OpenFileDialog { Title = $"Sélectionnez le fichier de sauvegarde pour '{gameName}'", FileName = selectedPath })
                    {
                        if (dialog.ShowDialog() != DialogResult.OK) return false;
                        selectedPath = dialog.FileName;
                    }
                }
            }

            return true;
        }
    }
}
