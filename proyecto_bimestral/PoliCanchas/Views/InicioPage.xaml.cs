using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = FechaHelper.Ahora();
    }

    // FAB (+) -> formulario de crear
    private async void OnFabTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("CrearReserva");

    // Toque en una tarjeta -> formulario de modificar
    private async void OnTarjetaTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("EditarReserva");

    // Botón "Eliminar" -> muestra el diálogo (solo maqueta visual)
    private void OnEliminarClicked(object? sender, EventArgs e)
        => Overlay.IsVisible = true;

    private void OnCancelarEliminar(object? sender, EventArgs e)
        => Overlay.IsVisible = false;

    private async void OnConfirmarEliminar(object? sender, EventArgs e)
    {
        Overlay.IsVisible = false;
        Snackbar.IsVisible = true;
        await Task.Delay(3000);
        Snackbar.IsVisible = false;
    }

    private void OnDeshacer(object? sender, TappedEventArgs e)
        => Snackbar.IsVisible = false;
}
