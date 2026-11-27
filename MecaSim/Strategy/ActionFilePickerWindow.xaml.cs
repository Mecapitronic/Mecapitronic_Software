using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using MecaSim.Classes;

namespace MecaSim.Strategy
{
    public partial class ActionFilePickerWindow : Window
    {
        public string SelectedFileName { get; private set; } = string.Empty;

        public ActionFilePickerWindow(ObservableCollection<ActionFileItem> availableFiles, string currentFileName)
        {
            InitializeComponent();

            // Add "None" option - Create a placeholder class or use a wrapper
            var noneItem = new NoneActionFileItem();
            FilesListBox.Items.Add(noneItem);

            // Add all files
            foreach (var file in availableFiles)
            {
                FilesListBox.Items.Add(file);
            }

            // Select current file or none
            if (string.IsNullOrEmpty(currentFileName))
            {
                FilesListBox.SelectedIndex = 0;
            }
            else
            {
                var selectedItem = FilesListBox.Items
                    .OfType<ActionFileItem>()
                    .FirstOrDefault(f => f.FileName == currentFileName);

                if (selectedItem != null)
                    FilesListBox.SelectedItem = selectedItem;
                else
                    FilesListBox.SelectedIndex = 0;
            }
        }

        private void FilesListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (FilesListBox.SelectedItem is NoneActionFileItem)
            {
                PreviewTextBox.Clear();
                FilePathTextBox.Text = string.Empty;
                return;
            }

            var selectedFile = FilesListBox.SelectedItem as ActionFileItem;
            if (selectedFile == null)
            {
                PreviewTextBox.Clear();
                FilePathTextBox.Text = string.Empty;
                return;
            }

            try
            {
                // Afficher le chemin du fichier
                FilePathTextBox.Text = selectedFile.FullPath;

                if (string.IsNullOrEmpty(selectedFile.FileName))
                {
                    PreviewTextBox.Clear();
                }
                else if (File.Exists(selectedFile.FullPath))
                {
                    PreviewTextBox.Text = File.ReadAllText(selectedFile.FullPath, System.Text.Encoding.UTF8);
                }
                else
                {
                    PreviewTextBox.Text = "[Fichier introuvable]";
                }
            }
            catch (Exception ex)
            {
                PreviewTextBox.Text = $"[Erreur : {ex.Message}]";
            }
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            if (FilesListBox.SelectedItem is NoneActionFileItem)
            {
                SelectedFileName = string.Empty;
            }
            else
            {
                var selectedFile = FilesListBox.SelectedItem as ActionFileItem;
                SelectedFileName = selectedFile?.FileName ?? string.Empty;
            }
            DialogResult = true;
            Close();
        }
    }

    // Helper class for "None" option
    internal sealed class NoneActionFileItem
    {
        public string DisplayName => "(Aucune action)";
        public string FileName => string.Empty;
    }
}
