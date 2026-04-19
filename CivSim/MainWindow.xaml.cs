using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Shapes;


namespace CivSim
{
    public partial class MainWindow : Window
    {
        // --- CLASS LEVEL VARIABLES (The "Fields") ---
        // These must be here so StartBtn_Click and UpdateUI can both see them.
        private DispatcherTimer _timer = new DispatcherTimer();
        private WorldState _world = new WorldState(new DateTime(2000, 1, 1));
        private OllamaService _theBrain = new OllamaService();

        public MainWindow()
        {
            InitializeComponent();

            // Set the source ONCE here.
            NewsFeed.ItemsSource = _world.HistoryLog;

            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += SimulationTick;
            UpdateUI();
        }

        // Fixes Error CS1061: This handles the button click in XAML
        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_timer.IsEnabled)
            {
                _timer.Start();
                if (sender is Button btn) btn.Content = "Simulation Running...";
            }
        }

        private async void SimulationTick(object sender, EventArgs e)
        {
            // 1. Advance time
            _world.CurrentDate = _world.CurrentDate.AddMonths(1);

            // 2. CALCULATE POPULATION GROWTH
            double growthRate = 1.0008;
            if (_world.PoliticalSystem.Contains("War")) growthRate = 0.999;
            _world.Population = (long)(_world.Population * growthRate);

            // 3. AI Event Logic (Every 6 months)
            if (_world.CurrentDate.Month % 6 == 0)
            {
                string newEvent = await _theBrain.AskTheBrain(_world);

                // Define all possible regions
                string[] regions = { "NorthAmerica", "SouthAmerica", "Europe", "Africa", "Asia", "Oceania" };
                string detectedRegion = "";

                // Check which region tag is in the AI response
                foreach (var region in regions)
                {
                    if (newEvent.Contains($"[EVENT:{region}]"))
                    {
                        detectedRegion = region;
                        break;
                    }
                }

                // Trigger visual effect if a region was found
                if (!string.IsNullOrEmpty(detectedRegion))
                {
                    await TriggerVisualEvent(detectedRegion, "Explosion");
                }

                // Clean the tags out of the news string
                string cleanNews = newEvent;
                foreach (var region in regions)
                {
                    cleanNews = cleanNews.Replace($"[EVENT:{region}]", "");
                }

                // 4. Update the History Log safely
                // Since we are using ObservableCollection, we just Insert once.
                _world.HistoryLog.Insert(0, $"[{_world.CurrentDate:yyyy}] {cleanNews.Trim()}");
            }

            // Update the labels (Date/Population)
            UpdateUI();
        }

        // Fixes Error CS0103: Provides the logic to refresh the screen
        private void UpdateUI()
        {
            DateDisplay.Text = $"Year: {_world.CurrentDate:yyyy}";
            StatsDisplay.Text = $"Population: {_world.Population:N0}";
            // NewsFeed updates itself automatically now!
        }

        private void InjectBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(PlayerInput.Text))
            {
                // Store the player's command to be sent to Ollama on the next tick
                _world.PendingIntervention = PlayerInput.Text;

                // Add a visual confirmation to the history immediately
                _world.HistoryLog.Insert(0, $"[USER COMMAND]: {PlayerInput.Text}");

                PlayerInput.Clear();
                UpdateUI();
            }
        }

        private async Task TriggerVisualEvent(string regionName, string eventType)
        {
            // Find the shape on the map
            var regionShape = WorldMap.FindName("Region_" + regionName) as System.Windows.Shapes.Path;

            if (regionShape != null)
            {
                // Move the explosion to the center of the continent shape
                double x = Canvas.GetLeft(regionShape) + 20;
                double y = Canvas.GetTop(regionShape) + 20;

                // If coordinates aren't set, we use a fallback
                if (double.IsNaN(x)) x = 100; // Simplified for now

                ExplosionGraphic.Visibility = Visibility.Visible;
                regionShape.Fill = System.Windows.Media.Brushes.Red; // Highlight the hit

                await Task.Delay(1000); // Wait 1 second

                ExplosionGraphic.Visibility = Visibility.Hidden;
                regionShape.Fill = System.Windows.Media.Brushes.DarkGray; // Leave it scarred
            }
        }
    }
}