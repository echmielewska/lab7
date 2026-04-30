using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;
using System.Collections.Generic;

namespace lab7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CountButton_Click(object? sender, RoutedEventArgs e)
        {
            var seq = InputTextBox.Text ?? string.Empty;

            // Keep only valid nucleotide characters and convert to uppercase
            var filtered = new string(seq.ToUpperInvariant().Where(c => "ACGT".Contains(c)).ToArray());

            var results = new Dictionary<string, int>();

            if (filtered.Length < 4)
            {
                ResultsListBox.ItemsSource = new List<string> { "Sekwencja zbyt krótka (wymagane >= 4 nukleotydy)" };
                return;
            }

            for (int i = 0; i <= filtered.Length - 4; i++)
            {
                var mer = filtered.Substring(i, 4);
                if (mer.All(c => "ACGT".Contains(c)))
                {
                    if (!results.ContainsKey(mer)) results[mer] = 0;
                    results[mer]++;
                }
            }

            // Prepare display: sort by count desc then by sequence
            var display = results
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key)
                .Select(kv => $"{kv.Key} : {kv.Value}")
                .ToList();

            if (display.Count == 0)
                display.Add("Brak poprawnych 4-merów w sekwencji");

            ResultsListBox.ItemsSource = display;
        }
    }
}
