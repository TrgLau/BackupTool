using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace BackupTool
{
    public class ProfilesForm : Form
    {
        public List<GameProfile> GameProfiles { get; private set; }

        private ListBox profilesListBox;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button saveButton;
        private Button cancelButton;

        public ProfilesForm(List<GameProfile> currentProfiles)
        {
            this.GameProfiles = (currentProfiles ?? new List<GameProfile>())
                .Select(p => new GameProfile
                {
                    Name = p.Name,
                    SavePath = p.SavePath,
                    BackupType = p.BackupType
                }).ToList();

            InitializeComponent();
            LoadProfilesToListBox();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            profilesListBox = new ListBox { Location = new System.Drawing.Point(12, 12), Size = new System.Drawing.Size(360, 200) };
            profilesListBox.DisplayMember = "Name";
            profilesListBox.SelectedIndexChanged += ProfilesListBox_SelectedIndexChanged;

            addButton = new Button { Text = "Ajouter...", Location = new System.Drawing.Point(12, 220), Size = new System.Drawing.Size(85, 28) };
            editButton = new Button { Text = "Modifier...", Location = new System.Drawing.Point(103, 220), Size = new System.Drawing.Size(85, 28), Enabled = false };
            deleteButton = new Button { Text = "Supprimer", Location = new System.Drawing.Point(194, 220), Size = new System.Drawing.Size(85, 28), Enabled = false };

            saveButton = new Button { Text = "Enregistrer", Location = new System.Drawing.Point(200, 260), Size = new System.Drawing.Size(85, 28), DialogResult = DialogResult.OK };
            cancelButton = new Button { Text = "Annuler", Location = new System.Drawing.Point(291, 260), Size = new System.Drawing.Size(85, 28), DialogResult = DialogResult.Cancel };

            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;

            this.ClientSize = new System.Drawing.Size(384, 296);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Gérer les profils de jeu";
            this.Controls.AddRange(new Control[] { profilesListBox, addButton, editButton, deleteButton, saveButton, cancelButton });
            this.AcceptButton = saveButton;
            this.CancelButton = cancelButton;
            this.ResumeLayout(false);
        }

        private void LoadProfilesToListBox()
        {
            profilesListBox.DataSource = null;
            profilesListBox.DataSource = GameProfiles;
            profilesListBox.DisplayMember = "Name";
        }

        private void ProfilesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isSelected = profilesListBox.SelectedItem != null;
            editButton.Enabled = isSelected;
            deleteButton.Enabled = isSelected;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var newProfile = new GameProfile();
            EditProfile(newProfile, isNew: true);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (profilesListBox.SelectedItem is GameProfile selectedProfile)
            {
                EditProfile(selectedProfile, isNew: false);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (profilesListBox.SelectedItem is GameProfile selectedProfile)
            {
                var result = MessageBox.Show(
                    $"Voulez-vous vraiment supprimer le profil '{selectedProfile.Name}' ?",
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    GameProfiles.Remove(selectedProfile);
                    LoadProfilesToListBox();
                }
            }
        }

        private void EditProfile(GameProfile profile, bool isNew)
        {
            string originalName = profile.Name;

            string gameName = Interaction.InputBox(
                "Nom du jeu :",
                isNew ? "Ajouter un profil" : "Modifier un profil",
                profile.Name);

            if (string.IsNullOrWhiteSpace(gameName)) return;

            if (GameProfiles.Any(p => p.Name.Equals(gameName, StringComparison.OrdinalIgnoreCase) && p.Name != originalName))
            {
                MessageBox.Show("Un profil avec ce nom existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedPath = profile.SavePath;
            BackupType backupType = profile.BackupType;

            if (!ProfileHelper.TrySelectGamePath(gameName, ref selectedPath, ref backupType))
                return;

            profile.Name = gameName;
            profile.SavePath = selectedPath;
            profile.BackupType = backupType;

            if (isNew)
            {
                GameProfiles.Add(profile);
            }

            LoadProfilesToListBox();
        }
    }
}
