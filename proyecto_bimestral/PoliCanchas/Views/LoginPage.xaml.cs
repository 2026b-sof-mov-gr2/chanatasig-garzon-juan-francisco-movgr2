using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = FechaHelper.Ahora();
    }

    // Solo navegación entre pantallas (no hay validación ni autenticación)
    private async void OnLoginClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//Main/Inicio");

    private async void OnRegistroTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("Registro");
}
