namespace PoliCanchas.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage()
    {
        InitializeComponent();
    }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//Main/Inicio");

    private async void OnLoginTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}
