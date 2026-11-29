using PoliCanchas.Models;
using PoliCanchas.Services;

namespace PoliCanchas.Views;

// La reserva llega desde Inicio con GoToAsync("EditarReserva", { "Reserva": reserva })
[QueryProperty(nameof(Reserva), "Reserva")]
public partial class EditarReservaPage : ContentPage
{
    private Reserva? _reserva;

    public Reserva? Reserva
    {
        get => _reserva;
        set
        {
            _reserva = value;
            CargarFormulario();
        }
    }

    public EditarReservaPage()
    {
        InitializeComponent();

        PickerCancha.ItemsSource = ReservaService.Canchas;
        PickerEstado.ItemsSource = ReservaService.Estados;
    }

    // Muestra los datos actuales de la reserva en los campos
    private void CargarFormulario()
    {
        if (_reserva is null) return;

        PickerCancha.SelectedItem = _reserva.Cancha;
        EntryNombre.Text = _reserva.Solicitante;
        FechaPicker.Date = _reserva.Fecha;
        HoraPicker.Time = _reserva.Hora;
        PickerEstado.SelectedIndex = (int)_reserva.Estado;
    }

    // ---------- UPDATE ----------
    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (_reserva is null) return;

        string cancha = PickerCancha.SelectedItem as string ?? "";
        string solicitante = EntryNombre.Text?.Trim() ?? "";
        DateTime fecha = FechaHelper.ComoFecha(FechaPicker.Date);
        TimeSpan hora = FechaHelper.ComoHora(HoraPicker.Time);

        if (cancha == "" || solicitante == "")
        {
            await DisplayAlert("Campos incompletos", "Selecciona la cancha y escribe el nombre del solicitante.", "Aceptar");
            return;
        }

        // Se ignora la propia reserva al buscar choques de horario
        if (ReservaService.Instancia.ExisteConflicto(cancha, fecha, hora, _reserva.Id))
        {
            await DisplayAlert("Horario no disponible",
                $"Ya existe otra reserva de «{cancha}» el {fecha:dd/MM/yyyy} a las {hora:hh\\:mm}.",
                "Aceptar");
            return;
        }

        // Se guarda una copia con los cambios (el original no se toca hasta este punto)
        var cambios = _reserva.Clonar();
        cambios.Cancha = cancha;
        cambios.Solicitante = solicitante;
        cambios.Fecha = fecha;
        cambios.Hora = hora;
        cambios.Estado = (EstadoCancha)PickerEstado.SelectedIndex;

        ReservaService.Instancia.Actualizar(cambios);
        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
