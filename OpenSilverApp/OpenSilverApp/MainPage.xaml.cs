using System;
using System.Windows;
using System.Windows.Controls;
using OpenSilverApp.Services;

namespace OpenSilverApp
{
    public partial class MainPage : Page
    {
        private readonly WeatherService _weatherService;

        public MainPage()
        {
            this.InitializeComponent();

            _weatherService = new WeatherService();

            // Load data automatically on page load
            this.Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadWeatherDataAsync();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadWeatherDataAsync();
        }

        private async System.Threading.Tasks.Task LoadWeatherDataAsync()
        {
            try
            {
                // Show loading state
                RefreshButton.IsEnabled = false;
                LoadingPanel.Visibility = Visibility.Visible;
                WeatherDataGrid.Visibility = Visibility.Collapsed;
                StatusText.Text = "Loading data from server...";

                // Fetch data from API
                var forecasts = await _weatherService.GetWeatherForecastsAsync();

                // Update UI
                WeatherDataGrid.ItemsSource = forecasts;
                WeatherDataGrid.Visibility = Visibility.Visible;
                LoadingPanel.Visibility = Visibility.Collapsed;

                StatusText.Text = $"Loaded {forecasts.Count} forecast(s)";
                FooterText.Text = $"Last updated: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
            finally
            {
                RefreshButton.IsEnabled = true;
            }
        }
    }
}
