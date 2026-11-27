using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using MecaSim.Classes;

namespace MecaSim.Strategy
{
    public partial class ActionFilesManagerWindow : Window
    {
        private readonly string actionsDirectory;
        public ObservableCollection<ActionFileItem> ActionFiles { get; } = new ObservableCollection<ActionFileItem>();
        private bool isEditorDirty = false;

        public ActionFilesManagerWindow(string actionsDirectory)
        {
            InitializeComponent();
            this.actionsDirectory = actionsDirectory;
            DataContext = this;

            if (!Directory.Exists(actionsDirectory))
                Directory.CreateDirectory(actionsDirectory);
        }

        public void RefreshFileList()
        {
            ActionFiles.Clear();
            if (Directory.Exists(actionsDirectory))
            {
                var files = Directory.GetFiles(actionsDirectory, "*.txt", SearchOption.TopDirectoryOnly)
                    .OrderBy(f => Path.GetFileName(f));

                foreach (string filePath in files)
                {
                    try
                    {
                        ActionFiles.Add(ActionFileItem.Create(filePath));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, $"Erreur lors de la lecture du fichier {Path.GetFileName(filePath)} :\n{ex.Message}",
                            "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void LoadFiles_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Charger des fichiers texte",
                Filter = "Fichiers texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*",
                Multiselect = true,
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != true)
                return;

            foreach (string sourceFile in dialog.FileNames)
            {
                try
                {
                    string fileName = Path.GetFileName(sourceFile);
                    if (IsValidFileName(fileName))
                    {
                        string destPath = Path.Combine(actionsDirectory, fileName);
                        File.Copy(sourceFile, destPath, true);
                    }
                    else
                    {
                        MessageBox.Show(this, $"Le nom de fichier '{fileName}' est invalide.", "Nom invalide", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Erreur lors du chargement du fichier :\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            RefreshFileList();
        }

        private void NewFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Créer un nouveau fichier texte",
                Filter = "Fichiers texte (*.txt)|*.txt",
                DefaultExt = ".txt",
                AddExtension = true,
                InitialDirectory = actionsDirectory
            };

            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                string fileName = Path.GetFileName(dialog.FileName);
                if (!IsValidFileName(fileName))
                {
                    MessageBox.Show(this, $"Le nom de fichier '{fileName}' est invalide.", "Nom invalide", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string filePath = Path.Combine(actionsDirectory, fileName);
                File.WriteAllText(filePath, string.Empty, Encoding.UTF8);
                RefreshFileList();

                var newItem = ActionFiles.FirstOrDefault(f => f.FileName == fileName);
                if (newItem != null)
                    FilesListBox.SelectedItem = newItem;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erreur lors de la création du fichier :\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilesListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (isEditorDirty)
            {
                var currentFile = e.RemovedItems[0] as ActionFileItem;
                string fileName = currentFile?.FileName ?? "fichier inconnu";
                string filePath = currentFile?.FullPath ?? "chemin inconnu";

                MessageBoxResult result = MessageBox.Show(this, 
                    $"Le fichier '{fileName}' n'a pas été enregistré.\n{filePath}\n\nVoulez-vous l'enregistrer ?",
                    "Fichier modifié", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    SaveFile(currentFile);
                else if (result == MessageBoxResult.Cancel)
                {
                    isEditorDirty = false;
                    var backupText = ContentTextBox.Text;
                    FilesListBox.SelectedItem = e.RemovedItems.Count > 0 ? e.RemovedItems[0] : null;
                    ContentTextBox.Text = backupText;
                    return;
                }

                isEditorDirty = false;
            }

            var selectedFile = FilesListBox.SelectedItem as ActionFileItem;
            if (selectedFile == null)
            {
                ContentTextBox.Clear();
                ContentTextBox.IsEnabled = false;
                FileNameDisplay.Text = "Aucun fichier sélectionné";
                FilePathTextBox.Text = string.Empty;
                DeleteFileButton.IsEnabled = false;
                SaveFileButton.IsEnabled = false;
                return;
            }

            try
            {
                ContentTextBox.Text = selectedFile.Content;
                ContentTextBox.IsEnabled = true;
                FileNameDisplay.Text = selectedFile.FileName;
                FilePathTextBox.Text = selectedFile.FullPath;
                DeleteFileButton.IsEnabled = true;
                SaveFileButton.IsEnabled = false;
                isEditorDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erreur lors du chargement du fichier :\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ContentTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            isEditorDirty = true;
            SaveFileButton.IsEnabled = true;
        }

        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            var selectedFile = FilesListBox.SelectedItem as ActionFileItem;
            if (selectedFile == null)
                return;
            SaveFile(selectedFile);
        }

        private void SaveFile(ActionFileItem actionFileItem)
        {
            try
            {
                actionFileItem.Content = ContentTextBox.Text;
                actionFileItem.Save();
                isEditorDirty = false;
                SaveFileButton.IsEnabled = false;
                MessageBox.Show(this, "Fichier enregistré avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erreur lors de l'enregistrement du fichier :\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void DeleteFile_Click(object sender, RoutedEventArgs e)
        {
            var selectedFile = FilesListBox.SelectedItem as ActionFileItem;
            if (selectedFile == null)
                return;

            MessageBoxResult result = MessageBox.Show(this, $"Êtes-vous sûr de vouloir supprimer '{selectedFile.FileName}' ?",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                selectedFile.Delete();
                RefreshFileList();
                ContentTextBox.Clear();
                ContentTextBox.IsEnabled = false;
                FileNameDisplay.Text = "Aucun fichier sélectionné";
                FilePathTextBox.Text = string.Empty;
                DeleteFileButton.IsEnabled = false;
                SaveFileButton.IsEnabled = false;
                isEditorDirty = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Erreur lors de la suppression du fichier :\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            char[] invalidChars = { ':', '*', '?', '"', '<', '>', '|', '\\', '/', '.', '.' };
            if (fileName.IndexOfAny(invalidChars.Where(c => c != '.').ToArray()) >= 0)
                return false;

            if (fileName.StartsWith(".") || fileName.EndsWith("."))
                return false;

            if (fileName.Contains(".."))
                return false;

            return true;
        }
    }
}
