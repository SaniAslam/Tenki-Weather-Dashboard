
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Media;
using System;
using System.Net.Http;

namespace WeatherDashboard;

public partial class MainWindow : Window
{
    private readonly WeatherService weatherService = new WeatherService();
    private bool isSelectingSuggestion = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    // Gérer les touches du clavier
    private void CityInput_KeyDown(object? sender, KeyEventArgs e)
    {
        var cityInput = this.FindControl<TextBox>("CityInput");
        var suggestionsList = this.FindControl<ListBox>("CitySuggestions");

        if (cityInput is null || suggestionsList is null)
            return;

        // Si aucune suggestion n'est affichée, Entrée lance la recherche
        if (!suggestionsList.IsVisible || suggestionsList.Items.Count == 0)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SearchButton_Click(sender, new RoutedEventArgs());
            }

            return;
        }

        // Tab : passer à la suggestion suivante
        if (e.Key == Key.Tab)
        {
            e.Handled = true;

            if (suggestionsList.SelectedIndex < 0)
            {
                suggestionsList.SelectedIndex = 0;
            }
            else
            {
                suggestionsList.SelectedIndex =
                    (suggestionsList.SelectedIndex + 1) % suggestionsList.Items.Count;
            }
        }

        // Entrée : confirmer la sélection et lancer la météo
        else if (e.Key == Key.Enter)
        {
            e.Handled = true;

            if (suggestionsList.SelectedItem is string selectedCity)
            {
                isSelectingSuggestion = true;

                cityInput.Text = selectedCity;
                cityInput.CaretIndex = selectedCity.Length;
                suggestionsList.IsVisible = false;

                isSelectingSuggestion = false;

                SearchButton_Click(sender, new RoutedEventArgs());
            }
            else
            {
                SearchButton_Click(sender, new RoutedEventArgs());
            }
        }
    }

    // Afficher les suggestions pendant la saisie
    private async void CityInput_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var cityInput = this.FindControl<TextBox>("CityInput");
        var suggestionsList = this.FindControl<ListBox>("CitySuggestions");

        if (cityInput is null || suggestionsList is null)
            return;

        if (isSelectingSuggestion)
        {
            suggestionsList.IsVisible = false;
            return;
        }

        string search = cityInput.Text?.Trim() ?? "";

        if (search.Length < 2)
        {
            suggestionsList.IsVisible = false;
            return;
        }

        try
        {
            var suggestions = await weatherService.GetCitySuggestionsAsync(search);

            suggestionsList.ItemsSource = suggestions;
            suggestionsList.IsVisible = suggestions.Count > 0;
        }
        catch
        {
            suggestionsList.IsVisible = false;
        }
    }

    // Choisir l'emoji selon le code météo
    private string GetWeatherEmoji(int code)
    {
        return code switch
        {
            0 => "☀️",
            1 => "🌤️",
            2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            51 or 53 or 55 => "🌦️",
            61 or 63 or 65 => "🌧️",
            71 or 73 or 75 => "❄️",
            80 or 81 or 82 => "🌧️",
            95 or 96 or 99 => "⛈️",
            _ => "🌡️"
        };
    }

    // Rechercher et afficher la météo
    private async void SearchButton_Click(object? sender, RoutedEventArgs e)
    {
        var cityInput = this.FindControl<TextBox>("CityInput");
        var resultText = this.FindControl<TextBlock>("ResultText");
        var searchButton = this.FindControl<Button>("SearchButton");

        var cityResult = this.FindControl<TextBlock>("CityResult");
        var temperatureResult = this.FindControl<TextBlock>("TemperatureResult");
        var humidityResult = this.FindControl<TextBlock>("HumidityResult");
        var windResult = this.FindControl<TextBlock>("WindResult");
        var weatherEmoji = this.FindControl<TextBlock>("WeatherEmoji");

        if (cityInput is null || resultText is null ||
            searchButton is null || cityResult is null ||
            temperatureResult is null || humidityResult is null ||
            windResult is null || weatherEmoji is null)
        {
            return;
        }

        string city = cityInput.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(city))
        {
            resultText.Text = "Veuillez saisir une ville.";
            return;
        }

        try
        {
            searchButton.IsEnabled = false;
            resultText.Text = "Recherche de la météo en cours...";

            WeatherInfo? weather =
                await weatherService.GetWeatherAsync(city);

            if (weather is null)
            {
                resultText.Text = "Ville introuvable. Réessayez.";
                return;
            }

            cityResult.Text = weather.City;
            temperatureResult.Text = $"{weather.Temperature:F1} °C";
            humidityResult.Text = $"Humidité : {weather.Humidity} %";
            windResult.Text = $"Vent : {weather.WindSpeed:F1} km/h";
            weatherEmoji.Text = GetWeatherEmoji(weather.WeatherCode);

            resultText.Text = "Météo mise à jour avec succès.";
        }
        catch (HttpRequestException)
        {
            resultText.Text = "Erreur réseau. Vérifiez votre connexion.";
        }
        catch (Exception ex)
        {
            resultText.Text = $"Une erreur est survenue : {ex.Message}";
        }
        finally
        {
            searchButton.IsEnabled = true;
        }
    }

    // Thème sombre
    private void DarkTheme_Click(object? sender, RoutedEventArgs e)
    {
        ChangeTheme(
            "#171b20", "#1e1e1f", "#474b53",
            "#FFFFFF", "#AFC0D8", "#71839E", "#40516A");
    }

    //Thème clair
    private void BlueTheme_Click(object? sender, RoutedEventArgs e)
    {
        ChangeTheme(
            "#101827", "#1E2C42", "#3478F6",
            "#FFFFFF", "#AFC0D8", "#71839E", "#40516A");
    }

    // Thème océan
    private void OceanTheme_Click(object? sender, RoutedEventArgs e)
    {
        ChangeTheme(
            "#102C35", "#1B4854", "#38BDF8",
            "#FFFFFF", "#A5D5DC", "#78AAB3", "#35616B");
    }

    // Thème violet
    private void PurpleTheme_Click(object? sender, RoutedEventArgs e)
    {
        ChangeTheme(
            "#30213F", "#49315D", "#C084FC",
            "#FFFFFF", "#D4BCEB", "#A98BC2", "#7b5995");
    }

    // Appliquer les couleurs du thème choisi
    private void ChangeTheme(
        string background,
        string card,
        string accent,
        string text,
        string secondary,
        string muted,
        string separator)
    {
        Resources["BackgroundBrush"] =
            new SolidColorBrush(Color.Parse(background));

        Resources["CardBrush"] =
            new SolidColorBrush(Color.Parse(card));

        Resources["AccentBrush"] =
            new SolidColorBrush(Color.Parse(accent));

        Resources["TextBrush"] =
            new SolidColorBrush(Color.Parse(text));

        Resources["SecondaryTextBrush"] =
            new SolidColorBrush(Color.Parse(secondary));

        Resources["MutedTextBrush"] =
            new SolidColorBrush(Color.Parse(muted));

        Resources["SeparatorBrush"] =
            new SolidColorBrush(Color.Parse(separator));
    }
}
