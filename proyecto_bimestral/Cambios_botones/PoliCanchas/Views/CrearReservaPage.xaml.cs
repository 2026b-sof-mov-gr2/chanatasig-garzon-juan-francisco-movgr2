namespace PoliCanchas.Views;

public partial class CrearReservaPage : ContentPage
{
    public CrearReservaPage()
    {
        InitializeComponent();
    }

    // Habilita "Crear reserva" cuando hay cancha y nombre (solo comportamiento visual)
    private void OnCampoCambiado(object? sender, EventArgs e)
    {
        bool completo = PickerCancha.SelectedIndex >= 0
                        && !string.IsNullOrWhiteSpace(EntryNombre.Text);
        BotonCrear.IsEnabled = completo;
        AvisoCampos.IsVisible = !completo;
    }

    private async void OnCrearClicked(object? sender, EventArgs e)
    {
        await DisplayAlert("Reserva creada", "La reserva se registró correctamente.", "Aceptar");
        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
