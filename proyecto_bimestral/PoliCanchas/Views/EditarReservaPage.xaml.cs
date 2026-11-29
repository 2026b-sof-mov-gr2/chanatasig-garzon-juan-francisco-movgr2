namespace PoliCanchas.Views;

public partial class EditarReservaPage : ContentPage
{
    public EditarReservaPage()
    {
        InitializeComponent();
        Fecha.Date = new DateTime(2026, 11, 10);   // dato de ejemplo
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");

    private async void OnCancelarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
