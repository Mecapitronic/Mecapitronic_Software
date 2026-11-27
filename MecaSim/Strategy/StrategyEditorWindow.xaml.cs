using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using MecaSim.Classes;

namespace MecaSim.Strategy
{
    public partial class StrategyEditorWindow : Window
    {
        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private string currentStrategyDirectoryPath = string.Empty;
        private string currentStrategyFilePath = string.Empty;
        public ObservableCollection<StrategyAction> Actions { get; } = new ObservableCollection<StrategyAction>();
        public ObservableCollection<ActionFileItem> ActionFiles { get; } = new ObservableCollection<ActionFileItem>();
        public string Date { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

        public static StrategyEditorWindowDesignData DesignData { get; } = new StrategyEditorWindowDesignData();

        public StrategyEditorWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ushort nextId = Actions.Count == 0 || Actions.Max(action => (int)action.ID) < ushort.MaxValue
                ? (ushort)(Actions.Count == 0 ? 1 : Actions.Max(action => (int)action.ID) + 1)
                : (ushort)0;

            var action = new StrategyAction { ID = nextId };
            Actions.Add(action);
            ActionsGrid.SelectedItem = action;
            ActionsGrid.ScrollIntoView(action);
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            foreach (StrategyAction action in ActionsGrid.SelectedItems.Cast<StrategyAction>().ToList())
                Actions.Remove(action);
        }

        private void ActionsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            int selectedCount = ActionsGrid.SelectedItems.Count;
            RemoveButton.IsEnabled = selectedCount > 0;
            RemoveButton.Content = selectedCount > 1 ? "Supprimer les actions" : "Supprimer l'action";
        }

        private void ManageActionFiles_Click(object sender, RoutedEventArgs e)
        {
            var managerWindow = new ActionFilesManagerWindow(currentStrategyDirectoryPath)
            {
                Owner = this
            };
            managerWindow.RefreshFileList();
            managerWindow.Show();
            RefreshActionFilesList();
        }

        private void RefreshActionFilesList()
        {
            ActionFiles.Clear();
            if (Directory.Exists(currentStrategyDirectoryPath))
            {
                var files = Directory.GetFiles(currentStrategyDirectoryPath, "*.txt", SearchOption.TopDirectoryOnly)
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

        private void ChooseAllow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is StrategyAction action)
                ChooseActionReference(action, true);
        }

        private void ChooseDeny_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is StrategyAction action)
                ChooseActionReference(action, false);
        }

        private void ChooseActionReference(StrategyAction action, bool isAllow)
        {
            var selectedValues = isAllow ? action.Allow : action.Deny;
            var picker = new ActionReferencePickerWindow(Actions, selectedValues, isAllow ? "Actions à autoriser" : "Actions à interdire")
            {
                Owner = this
            };

            if (picker.ShowDialog() == true)
            {
                if (isAllow)
                    action.Allow = picker.SelectedActionIds.ToList();
                else
                    action.Deny = picker.SelectedActionIds.ToList();

                ActionsGrid.Items.Refresh();
            }
        }

        private void ChoosePreAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is StrategyAction action)
                ChooseActionFile(action, true);
        }

        private void ChoosePostAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is StrategyAction action)
                ChooseActionFile(action, false);
        }

        private void ChooseActionFile(StrategyAction action, bool isPre)
        {
            RefreshActionFilesList();
            var picker = new ActionFilePickerWindow(ActionFiles, isPre ? action.Pre : action.Post)
            {
                Owner = this
            };

            if (picker.ShowDialog() == true)
            {
                if (isPre)
                    action.Pre = picker.SelectedFileName;
                else
                    action.Post = picker.SelectedFileName;

                ActionsGrid.Items.Refresh();
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Ouvrir un fichier de stratégie",
                Filter = "Fichiers JSON (*.json)|*.json|Tous les fichiers (*.*)|*.*",
                FileName = "Actions.json"
            };

            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                StrategyActionFile file = JsonSerializer.Deserialize<StrategyActionFile>(File.ReadAllText(dialog.FileName), jsonOptions);
                if (file == null || file.Actions == null)
                    throw new InvalidDataException("Le fichier doit contenir les propriétés 'date' et 'actions'.");

                Actions.Clear();
                foreach (StrategyAction action in file.Actions)
                    Actions.Add(action);
                Date = file.Date ?? string.Empty;
                currentStrategyFilePath = dialog.FileName;
                currentStrategyDirectoryPath = Path.GetDirectoryName(currentStrategyFilePath);
                FilePathTextBox.Text = currentStrategyFilePath;
                DataContext = null;
                DataContext = this;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Impossible de lire le fichier :\n" + ex.Message, "Erreur de lecture", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            ActionsGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Cell, true);
            ActionsGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);

            var dialog = new SaveFileDialog
            {
                Title = "Enregistrer le fichier de stratégie",
                Filter = "Fichiers JSON (*.json)|*.json|Tous les fichiers (*.*)|*.*",
                FileName = "Actions.json",
                DefaultExt = ".json",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                Date = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
                DateTextBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.UpdateTarget();
                var file = new StrategyActionFile { Date = Date, Actions = Actions.ToList() };
                File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(file, jsonOptions));
                currentStrategyFilePath = dialog.FileName;
                currentStrategyDirectoryPath = Path.GetDirectoryName(currentStrategyFilePath);
                FilePathTextBox.Text = currentStrategyFilePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Impossible d'enregistrer le fichier :\n" + ex.Message, "Erreur d'enregistrement", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class StrategyEditorWindowDesignData
    {
        public string Date { get; } = "2026-11-26T15:44:00Z";

        public ObservableCollection<StrategyAction> Actions { get; } = new ObservableCollection<StrategyAction>
        {
            new StrategyAction { ID = 1, Description = "Prise du 1er element", VertexID = 2, Available = true, Iteration = 1, Pre = "PrePrise.txt", Allow = new System.Collections.Generic.List<byte> { 2, 3 }, Deny = new System.Collections.Generic.List<byte> { 4 } },
            new StrategyAction { ID = 2, Description = "Depose du 1er element", VertexID = 5, Iteration = 1, Post = "Depose.txt", Allow = new System.Collections.Generic.List<byte> { 3 } },
            new StrategyAction { ID = 3, Description = "Prise du 2eme element", VertexID = 6, Iteration = 1, Pre = "PrePrise.txt", Allow = new System.Collections.Generic.List<byte> { 2 }, Deny = new System.Collections.Generic.List<byte> { 1, 4 } }
        };
    }

    public class StrategyActionFile
    {
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("actions")]
        public System.Collections.Generic.List<StrategyAction> Actions { get; set; } = new System.Collections.Generic.List<StrategyAction>();
    }

    public class StrategyAction
    {
        [JsonPropertyName("ID")]
        public ushort ID { get; set; }

        [JsonPropertyName("desc")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("vertexID")]
        public byte VertexID { get; set; }

        [JsonPropertyName("available")]
        public bool Available { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }

        [JsonPropertyName("iteration")]
        public byte Iteration { get; set; }

        [JsonPropertyName("pre")]
        public string Pre { get; set; } = string.Empty;

        [JsonPropertyName("post")]
        public string Post { get; set; } = string.Empty;

        [JsonPropertyName("allow")]
        public List<byte> Allow { get; set; } = new List<byte>();

        [JsonIgnore]
        public string AllowDisplay => Allow.Count == 0 ? "[]" : "[" + string.Join(", ", Allow) + "]";

        [JsonPropertyName("deny")]
        public List<byte> Deny { get; set; } = new List<byte>();

        [JsonIgnore]
        public string DenyDisplay => Deny.Count == 0 ? "[]" : "[" + string.Join(", ", Deny) + "]";
    }
}
