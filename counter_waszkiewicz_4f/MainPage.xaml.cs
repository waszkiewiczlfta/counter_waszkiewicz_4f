using System.Collections.ObjectModel;
using counter_waszkiewicz_4f.Models;

namespace counter_waszkiewicz_4f
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Counter> counters = new();
        private string filePath = Path.Combine(FileSystem.AppDataDirectory, "counters.txt");

        public MainPage()
        {
            InitializeComponent();
            LoadCounters();
            RenderCounters();
        }

        private async void OnAddCounterClicked(object sender, EventArgs e)
        {
            string name = nameEntry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                await DisplayAlert("Błąd", "Podaj nazwę licznika.", "OK");
                return;
            }

            int startValue = 0;
            int.TryParse(startValueEntry.Text, out startValue);

            var counter = new Counter { Name = name, Value = startValue };
            counters.Add(counter);
            SaveCounters();
            RenderCounters();

            nameEntry.Text = "";
            startValueEntry.Text = "";
        }

        private void RenderCounters()
        {
            counterList.Children.Clear();

            foreach (var counter in counters)
            {
                var label = new Label
                {
                    Text = $"{counter.Name}: {counter.Value}",
                    FontSize = 18,
                    HorizontalOptions = LayoutOptions.Center
                };

                var plusButton = new Button { Text = "+", WidthRequest = 50 };
                var minusButton = new Button { Text = "-", WidthRequest = 50 };

                plusButton.Clicked += (s, e) =>
                {
                    counter.Value++;
                    label.Text = $"{counter.Name}: {counter.Value}";
                    SaveCounters();
                };

                minusButton.Clicked += (s, e) =>
                {
                    counter.Value--;
                    label.Text = $"{counter.Name}: {counter.Value}";
                    SaveCounters();
                };

                var layout = new HorizontalStackLayout
                {
                    Spacing = 10,
                    Children = { label, minusButton, plusButton }
                };

                counterList.Children.Add(layout);
            }
        }

        private void SaveCounters()
        {
            try
            {
                var lines = counters.Select(c => $"{c.Name}|{c.Value}");
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd zapisu: {ex.Message}");
            }
        }

        private void LoadCounters()
        {
            try
            {
                if (!File.Exists(filePath))
                    return;

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int val))
                    {
                        counters.Add(new Counter { Name = parts[0], Value = val });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd wczytywania: {ex.Message}");
            }
        }
    }
}
