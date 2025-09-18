using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace BackupTool
{
    public partial class MainForm : Form
    {
        private ContextMenuStrip savesListContextMenu;
        private ToolStripMenuItem deleteMenuItem;
        private ToolStripMenuItem renameMenuItem;

        private const int WM_HOTKEY = 0x0312;
        private int _hotKeyId = 0;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [Flags]
        private enum KeyModifiers : uint
        {
            None = 0,
            Alt = 1,
            Control = 2,
            Shift = 4,
            Win = 8
        }

        private BackupService _backupService;
        private readonly KeyboardHook _keyboardHook;
        private readonly StatusManager _statusManager;
        private ConfigurationService _configService;
        private Timer autoBackupTimer;
        private int sortColumn = -1;
        private bool sortAscending = true;
        private List<GameProfile> _gameProfiles;
        private GameProfile _currentGame;
        private Timer renameTimer;
        private bool awaitingRename = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeContextMenu();
            _statusManager = new StatusManager(this.statusLabel);
            _keyboardHook = new KeyboardHook();
            _keyboardHook.KeyPressed += GlobalKeyPressed;
            savesList.MouseDown += SavesList_MouseDown;

        }
       

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            DeleteSelectedSave();
        }

        private void RenameMenuItem_Click(object sender, EventArgs e)
        {
            if (savesList.SelectedItems.Count == 0) return;

            var item = savesList.SelectedItems[0];
            item.BeginEdit();
        }

        private void SavesList_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var info = savesList.HitTest(e.Location);
                if (info.Item != null)
                {
                    info.Item.Selected = true; 
                    savesListContextMenu.Show(savesList, e.Location);
                }
            }
        }

        private void InitializeContextMenu()
        {
            savesListContextMenu = new ContextMenuStrip();

            deleteMenuItem = new ToolStripMenuItem("Supprimer la sélection");
            renameMenuItem = new ToolStripMenuItem("Renommer la sauvegarde");

            deleteMenuItem.Click += DeleteMenuItem_Click;
            renameMenuItem.Click += RenameMenuItem_Click;

            savesListContextMenu.Items.AddRange(new ToolStripItem[]
            {
                deleteMenuItem,
                renameMenuItem
            });

            savesList.ContextMenuStrip = savesListContextMenu;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            _configService = ConfigurationService.Load();

            autoBackupTimer = new Timer();
            autoBackupTimer.Tick += AutoBackupTimer_Tick;

            autoBackupCheckBox.Checked = _configService.AutoBackupEnabled;
            intervalSelector.Value = _configService.AutoBackupIntervalMinutes;

            if (autoBackupCheckBox.Checked)
            {
                autoBackupTimer.Interval = (int)intervalSelector.Value * 60 * 1000;
                autoBackupTimer.Start();
            }

            _keyboardHook.SetHook();
            RegisterGlobalHotKey(_configService.ShortcutKey);

            _gameProfiles = _configService.GameProfiles ?? new List<GameProfile>();
            RefreshGameSelectionComboBox();
        }

        private void SavesList_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == sortColumn)
            {
                sortAscending = !sortAscending;
            }
            else
            {
                sortColumn = e.Column;
                sortAscending = true;
            }

            savesList.ListViewItemSorter = new ListViewItemComparer(e.Column, sortAscending);
            savesList.Sort();
        }
        private void AutoBackupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (autoBackupCheckBox.Checked)
            {
                autoBackupTimer.Interval = (int)intervalSelector.Value * 60 * 1000;
                autoBackupTimer.Start();
                _statusManager.ShowInfo($"Sauvegarde auto activée toutes les {intervalSelector.Value} min.");
            }
            else
            {
                autoBackupTimer.Stop();
                _statusManager.ShowWarning("Sauvegarde auto désactivée.");
            }
        }

        private void IntervalSelector_ValueChanged(object sender, EventArgs e)
        {
            autoBackupTimer.Interval = (int)intervalSelector.Value * 60 * 1000;
            if (autoBackupCheckBox.Checked)
            {
                _statusManager.ShowInfo($"Intervalle ajusté : {intervalSelector.Value} min.");
            }
        }

        private void AutoBackupTimer_Tick(object sender, EventArgs e)
        {
            CreateBackupAndRefresh();
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _keyboardHook.Dispose();
            UnregisterGlobalHotKey();

            _configService.GameProfiles = _gameProfiles;
            _configService.Save();
        }

        private void GlobalKeyPressed(object sender, KeyPressedEventArgs e)
        {
            CreateBackupAndRefresh();
        }

        private void OpenShortcutSettings()
        {
            using (var settingsForm = new ShortcutSettingsForm(_configService.ShortcutKey))
            {
                if (settingsForm.ShowDialog(this) == DialogResult.OK)
                {
                    _configService.ShortcutKey = settingsForm.SelectedKey;
                    _configService.Save();

                    UnregisterGlobalHotKey();
                    RegisterGlobalHotKey(_configService.ShortcutKey);

                    _statusManager.ShowInfo($"Nouveau raccourci enregistré : {_configService.ShortcutKey}");
                }
            }
        }

        private void ManageProfiles_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new ProfilesForm(_gameProfiles))
            {
                if (settingsForm.ShowDialog(this) == DialogResult.OK)
                {
                    _gameProfiles = settingsForm.GameProfiles;
                    _configService.GameProfiles = _gameProfiles;
                    _configService.Save();
                    RefreshGameSelectionComboBox();
                    _statusManager.ShowInfo("Profils mis à jour.");
                }
            }
        }

        private void RefreshGameSelectionComboBox()
        {
            string previouslySelectedGameName = _currentGame?.Name;

            gameSelectionComboBox.DataSource = null;
            gameSelectionComboBox.DataSource = _gameProfiles;
            gameSelectionComboBox.DisplayMember = "Name";

            if (previouslySelectedGameName != null)
            {
                var gameToSelect = _gameProfiles.FirstOrDefault(p => p.Name == previouslySelectedGameName);
                if (gameToSelect != null)
                    gameSelectionComboBox.SelectedItem = gameToSelect;
                else if (_gameProfiles.Any())
                    gameSelectionComboBox.SelectedIndex = 0;
            }

            if (!_gameProfiles.Any())
            {
                _currentGame = null;
                _backupService = null;
                savesList.Items.Clear();
                ClearPreview();
                _statusManager.ShowError("Aucun profil n'est configuré.");
            }
        }

        private void CreateBackupAndRefresh()
        {
            if (_backupService == null)
            {
                _statusManager.ShowError("Veuillez d'abord sélectionner un jeu.");
                return;
            }

            try
            {
                _backupService.CreateBackup();
                _statusManager.ShowInfo("Succès ! Sauvegarde créée.");
                LoadSavesList();
            }
            catch (Exception ex)
            {
                _statusManager.ShowError($"Erreur lors de la création : {ex.Message}");
            }
        }

        private void LoadSavesList()
        {
            savesList.Items.Clear();
            if (_backupService == null) return;

            try
            {
                var items = _backupService.GetBackupItems();
                foreach (var item in items)
                {
                    var fileInfo = new FileInfo(item.FilePath);
                    string displayName = Path.GetFileNameWithoutExtension(item.FilePath);

                    var listViewItem = new ListViewItem(displayName);
                    listViewItem.SubItems.Add(fileInfo.LastWriteTime.ToString("dd/MM/yyyy HH:mm"));
                    listViewItem.SubItems.Add($"{fileInfo.Length / 1024} Ko");

                    listViewItem.Tag = item;
                    savesList.Items.Add(listViewItem);
                }
            }
            catch (Exception ex)
            {
                _statusManager.ShowError($"Erreur chargement des sauvegardes : {ex.Message}");
            }
        }

        private void DeleteSelectedSave()
        {
            if (savesList.SelectedItems.Count == 0) return;

            var selectedItems = savesList.SelectedItems.Cast<ListViewItem>().ToList();

            var message = selectedItems.Count == 1
                ? $"Voulez-vous vraiment supprimer la sauvegarde :\n{Path.GetFileName(((SaveItem)selectedItems[0].Tag).FilePath)} ?"
                : $"Voulez-vous vraiment supprimer {selectedItems.Count} sauvegardes sélectionnées ?";

            var result = MessageBox.Show(
                message,
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                foreach (var listViewItem in selectedItems)
                {
                    if (listViewItem.Tag is SaveItem item)
                    {
                        try
                        {
                            _backupService.DeleteBackup(item.FilePath);
                            _statusManager.ShowWarning($"Supprimée : {Path.GetFileName(item.FilePath)}");
                        }
                        catch (Exception ex)
                        {
                            _statusManager.ShowError($"Erreur suppression {Path.GetFileName(item.FilePath)} : {ex.Message}");
                        }
                    }
                }

                LoadSavesList();
                ClearPreview();
            }
        }

        private void BackupButton_Click(object sender, EventArgs e) => CreateBackupAndRefresh();

        private void OpenOutputButton_Click(object sender, EventArgs e)
        {
            if (_currentGame != null)
                OpenDirectory(AppSettings.GetOutputDirectoryForGame(_currentGame.Name));
        }

        private void OpenSourceButton_Click(object sender, EventArgs e)
        {
            if (_currentGame == null) return;

            string dir = _currentGame.BackupType == BackupType.Directory
                ? _currentGame.SavePath
                : Path.GetDirectoryName(_currentGame.SavePath);

            if (Directory.Exists(dir))
                Process.Start("explorer.exe", dir);
            else
                _statusManager.ShowError($"Le dossier n'existe pas : {dir}");
        }

        private void GameSelectionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gameSelectionComboBox.SelectedItem is GameProfile selectedGame)
            {
                _currentGame = selectedGame;
                _currentGame.SavePath = Path.GetFullPath(_currentGame.SavePath);

                string outputDir = AppSettings.GetOutputDirectoryForGame(_currentGame.Name);

                _backupService = new BackupService(
                                                    _currentGame.SavePath,
                                                    AppSettings.GetOutputDirectoryForGame(_currentGame.Name),
                                                    _currentGame.BackupType,
                                                    _currentGame.Name
                                                );
                _statusManager.ShowInfo($"Jeu sélectionné : '{_currentGame.Name}'. Prêt.");
                LoadSavesList();
                ClearPreview();
            }
            
            _statusManager.ShowInfo($"Chargement sauvegardes depuis : {_currentGame.Name} ({_currentGame.SavePath})");
            _statusManager.ShowInfo($"Dossier backup : {AppSettings.GetOutputDirectoryForGame(_currentGame.Name)}");

        }

        private void SavesList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && savesList.SelectedItems.Count > 0)
            {
                DeleteSelectedSave();
                e.Handled = true;
            }
        }

        private void PreviewBox_Click(object sender, EventArgs e)
        {
            if (previewBox.Image == null) return;
            using (var zoomForm = new ZoomForm(previewBox.Image))
            {
                zoomForm.ShowDialog(this);
            }
        }
        private void AddNewGame_Click(object sender, EventArgs e)
        {
            string gameName = Microsoft.VisualBasic.Interaction.InputBox(
                "Entrez le nom du jeu :", 
                "Ajouter un nouveau jeu", 
                ""
            );
            if (string.IsNullOrWhiteSpace(gameName)) return;

            if (_gameProfiles.Any(p => p.Name.Equals(gameName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Un profil avec ce nom existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedPath = null;
            BackupType backupType = BackupType.Directory;

            if (!ProfileHelper.TrySelectGamePath(gameName, ref selectedPath, ref backupType))
                return;

            var newProfile = new GameProfile { Name = gameName, SavePath = selectedPath, BackupType = backupType };
            _gameProfiles.Add(newProfile);
            _configService.GameProfiles = _gameProfiles;
            _configService.Save();

            gameSelectionComboBox.DataSource = null;
            gameSelectionComboBox.DataSource = _gameProfiles;
            gameSelectionComboBox.DisplayMember = "Name";
            gameSelectionComboBox.SelectedItem = newProfile;

            _statusManager.ShowInfo($"Profil ajouté : {gameName}");
        }
        private void SavesList_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            if (e.Label == null) return;

            var item = savesList.Items[e.Item];
            if (item.Tag is SaveItem save)
            {
                try
                {
                    string newName = e.Label.Trim();
                    if (!string.IsNullOrEmpty(newName))
                    {
                        _backupService.RenameBackup(save.FilePath, newName);
                        _statusManager.ShowInfo($"Renommé en : {newName}");
                        LoadSavesList();
                    }
                }
                catch (Exception ex)
                {
                    _statusManager.ShowError($"Erreur renommage : {ex.Message}");
                    e.CancelEdit = true;
                }
            }
        }

        private void SavesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (savesList.SelectedItems.Count > 0)
            {
                if (savesList.SelectedItems[0].Tag is SaveItem item)
                    ShowPreview(item.FilePath);
            }
            else
            {
                ClearPreview();
            }
        }

        private void ShowAboutDialog(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Outil de sauvegarde\nVersion 1.3\n\nRaccourci configuré dans les options.",
                "À propos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenDirectory(string path)
        {
            if (Directory.Exists(path))
                Process.Start("explorer.exe", path);
            else
                _statusManager.ShowError($"Le dossier n'existe pas : {path}");
        }

        private void ClearPreview()
        {
            previewBox.Image?.Dispose();
            previewBox.Image = null;
        }

        private void ShowPreview(string zipPath)
        {
            ClearPreview();
            if (!File.Exists(zipPath)) return;

            try
            {
                using (var zip = ZipFile.OpenRead(zipPath))
                {
                    var entry = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(AppSettings.ScreenshotEntryExtension, StringComparison.OrdinalIgnoreCase));
                    if (entry != null)
                    {
                        using (var ms = new MemoryStream())
                        {
                            using (var stream = entry.Open())
                                stream.CopyTo(ms);
                            ms.Position = 0;
                            previewBox.Image = Image.FromStream(ms);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _statusManager.ShowError($"Erreur chargement aperçu : {ex.Message}");
                ClearPreview();
            }
        }
        private void SavesList_DoubleClick(object sender, EventArgs e)
        {
            if (savesList.SelectedItems.Count == 0) return;

            var item = savesList.SelectedItems[0].Tag as SaveItem;
            if (item == null) return;

            var result = MessageBox.Show(
                $"Voulez-vous vraiment restaurer cette sauvegarde :\n{Path.GetFileName(item.FilePath)} ?\n\nUn backup avant écrasement sera créé.",
                "Confirmation restauration",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _backupService.RestoreSelectedSave(item.FilePath);
                    _statusManager.ShowInfo($"Sauvegarde restaurée : {Path.GetFileName(item.FilePath)}");
                    LoadSavesList();
                }
                catch (Exception ex)
                {
                    _statusManager.ShowError($"Erreur restauration : {ex.Message}");
                }
            }
        }

        private void RegisterGlobalHotKey(Keys key)
        {
            _hotKeyId++;

            Keys mainKey = key & Keys.KeyCode;

            uint modifiers = 0;
            if (key.HasFlag(Keys.Control)) modifiers |= (uint)KeyModifiers.Control;
            if (key.HasFlag(Keys.Shift))   modifiers |= (uint)KeyModifiers.Shift;
            if (key.HasFlag(Keys.Alt))     modifiers |= (uint)KeyModifiers.Alt;

            RegisterHotKey(this.Handle, _hotKeyId, modifiers, (uint)mainKey);
        }

        private void UnregisterGlobalHotKey()
        {
            if (_hotKeyId != 0)
                UnregisterHotKey(this.Handle, _hotKeyId);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == _hotKeyId)
                    CreateBackupAndRefresh();
            }
            base.WndProc(ref m);
        }
    }
}
