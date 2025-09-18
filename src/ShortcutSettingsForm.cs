using System;
using System.Windows.Forms;

namespace BackupTool
{
    public partial class ShortcutSettingsForm : Form
    {
        public Keys SelectedKey { get; private set; }

        public ShortcutSettingsForm(Keys currentKey)
        {
            InitializeComponent();
            txtCurrentKey.Text = currentKey.ToString();
        }

        private void ShortcutSettingsForm_KeyDown(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;

            Keys modifiers = Control.ModifierKeys;
            SelectedKey = modifiers | e.KeyCode;

            txtNewKey.Text = SelectedKey.ToString();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (SelectedKey == Keys.None || SelectedKey == Keys.ControlKey || SelectedKey == Keys.ShiftKey || SelectedKey == Keys.Menu)
            {
                MessageBox.Show("Veuillez appuyer sur une combinaison de touches valide pour définir le raccourci.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
