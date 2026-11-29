using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = $"Ahora: {FechaHelper.Ahora()}";
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//Login");
}
