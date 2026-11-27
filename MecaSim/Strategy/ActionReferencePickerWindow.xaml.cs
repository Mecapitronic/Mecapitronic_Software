using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MecaSim.Strategy
{
    public partial class ActionReferencePickerWindow : Window
    {
        public IReadOnlyList<byte> SelectedActionIds => ActionOptions.Children
            .OfType<CheckBox>()
            .Where(option => option.IsChecked == true && option.IsEnabled)
            .Select(option => (byte)option.Tag)
            .Where(id => id != 0)
            .ToList();

        public ActionReferencePickerWindow(IEnumerable<StrategyAction> actions, IEnumerable<byte> selectedActionIds, string targetDescription)
        {
            InitializeComponent();
            Title = targetDescription;
            InstructionsText.Text = "Choisissez l'action liée à « " + targetDescription + " » ou aucune action.";
            HashSet<byte> selectedIds = new HashSet<byte>(selectedActionIds ?? Enumerable.Empty<byte>());

            AddOption("Aucune action (0)", 0, selectedIds.Count == 0);

            List<StrategyAction> availableActions = actions.ToList();
            foreach (StrategyAction action in availableActions)
            {
                string description = string.IsNullOrWhiteSpace(action.Description) ? "Sans description" : action.Description;
                bool canBeReferenced = action.ID <= byte.MaxValue;
                string label = action.ID + " - " + description;
                if (!canBeReferenced)
                    label += " (ID hors plage allow/deny)";
                AddOption(label, canBeReferenced ? (byte)action.ID : (byte)0, selectedIds.Contains((byte)action.ID), canBeReferenced);
            }

            foreach (byte selectedId in selectedIds.Where(id => !availableActions.Any(action => action.ID == id)))
                AddOption("ID " + selectedId + " - action introuvable", selectedId, true);
        }

        private void AddOption(string label, byte id, bool isChecked, bool isEnabled = true)
        {
            var option = new CheckBox
            {
                Content = label,
                Tag = id,
                IsChecked = isChecked,
                IsEnabled = isEnabled,
                ToolTip = isEnabled ? null : "Les champs allow et deny sont stockés sur 8 bits.",
                Margin = new Thickness(4, 3, 4, 3)
            };
            option.Checked += Option_Checked;
            ActionOptions.Children.Add(option);
        }

        private void Option_Checked(object sender, RoutedEventArgs e)
        {
            if (!(sender is CheckBox selectedOption))
                return;

            if ((byte)selectedOption.Tag == 0)
            {
                foreach (CheckBox option in ActionOptions.Children.OfType<CheckBox>())
                    if (!ReferenceEquals(option, selectedOption))
                        option.IsChecked = false;
            }
            else
            {
                CheckBox noActionOption = ActionOptions.Children.OfType<CheckBox>().FirstOrDefault(option => (byte)option.Tag == 0);
                if (noActionOption != null)
                    noActionOption.IsChecked = false;
            }
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
