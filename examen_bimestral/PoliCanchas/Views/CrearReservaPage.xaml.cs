using PoliCanchas.Models;
using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class CrearReservaPage : ContentPage
{
    public CrearReservaPage()
    {
        InitializeComponent();

        PickerCancha.ItemsSource = ReservaService.Canchas;
        PickerEstado.ItemsSource = ReservaService.Estados;
        PickerEstado.SelectedIndex = 0;                  // Disponible

        FechaPicker.MinimumDate = DateTime.Today;        // no se reserva en el pasado
        FechaPicker.Date = DateTime.Today;
        HoraPicker.Time = new TimeSpan(8, 0, 0);
    }

    // Habilita "Crear reserva" solo cuando hay cancha y nombre
    private void OnCampoCambiado(object? sender, EventArgs e)
    {
        bool completo = PickerCancha.SelectedIndex >= 0
                        && !string.IsNullOrWhiteSpace(EntryNombre.Text);
        BotonCrear.IsEnabled = completo;
        AvisoCampos.IsVisible = !completo;
    }

    // ---------- CREATE ----------
    private async void OnCrearClicked(object? sender, EventArgs e)
    {
        string cancha = PickerCancha.SelectedItem as string ?? "";
        string solicitante = EntryNombre.Text?.Trim() ?? "";
        DateTime fecha = FechaHelper.ComoFecha(FechaPicker.Date);
        TimeSpan hora = FechaHelper.ComoHora(HoraPicker.Time);

        if (ReservaService.Instancia.ExisteConflicto(cancha, fecha, hora))
        {
            await DisplayAlert("Horario no disponible",
                $"Ya existe una reserva de «{cancha}» el {fecha:dd/MM/yyyy} a las {hora:hh\\:mm}.",
                "Aceptar");
            return;
        }

        ReservaService.Instancia.Crear(new Reserva
        {
            Cancha = cancha,
            Solicitante = solicitante,
            Fecha = fecha,
            Hora = hora,
            Estado = (EstadoCancha)PickerEstado.SelectedIndex
        });

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
