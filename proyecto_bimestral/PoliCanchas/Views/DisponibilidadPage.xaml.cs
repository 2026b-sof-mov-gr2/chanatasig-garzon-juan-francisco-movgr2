namespace PoliCanchas.Views;

public partial class DisponibilidadPage : ContentPage
{
    public DisponibilidadPage()
    {
        InitializeComponent();
    }

    // "Reservar" abre el formulario de nueva reserva
    private async void OnReservarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("CrearReserva");
}
