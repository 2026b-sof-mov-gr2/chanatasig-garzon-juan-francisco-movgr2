using System.Collections.ObjectModel;
using PoliCanchas.Models;
using PoliCanchas.Services;

namespace PoliCanchas.Views;

public partial class InicioPage : ContentPage
{
    private readonly ReservaService _servicio = ReservaService.Instancia;

    // Lista que se muestra: son las reservas de la colección en memoria que pasan los filtros
    private readonly ObservableCollection<Reserva> _visibles = new();

    private string _estadoFiltro = "Todas";

    private Reserva? _pendiente;      // reserva que el usuario quiere eliminar (esperando confirmación)
    private Reserva? _eliminada;      // última eliminada (para Deshacer)
    private int _indiceEliminada;     // posición que tenía en la lista
    private int _version;             // evita que un Snackbar viejo oculte uno nuevo

    public InicioPage()
    {
        InitializeComponent();

        ListaReservas.ItemsSource = _visibles;

        // Cada vez que se crea, edita o elimina una reserva, la lista visible se recalcula
        _servicio.Reservas.CollectionChanged += (_, _) => Refrescar();

        Refrescar();
        ActualizarChips();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        FechaHora.Text = FechaHelper.Ahora();

        string nombre = AuthService.Instancia.UsuarioActual?.PrimerNombre ?? "";
        Saludo.Text = nombre == "" ? "Hola" : $"Hola, {nombre}";
    }

    // ===================== FILTROS =====================

    private void OnBuscarCambiado(object? sender, TextChangedEventArgs e) => Refrescar();

    private void OnFiltroEstado(object? sender, TappedEventArgs e)
    {
        _estadoFiltro = e.Parameter as string ?? "Todas";
        ActualizarChips();
        Refrescar();
    }

    /// <summary>Aplica la búsqueda y el filtro por estado y reconstruye la lista visible.</summary>
    private void Refrescar()
    {
        string texto = BuscarEntry.Text?.Trim() ?? "";

        IEnumerable<Reserva> consulta = _servicio.Reservas;

        if (_estadoFiltro != "Todas")
            consulta = consulta.Where(r => r.EstadoTexto == _estadoFiltro);

        if (texto.Length > 0)
            consulta = consulta.Where(r =>
                r.Cancha.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                r.Solicitante.Contains(texto, StringComparison.OrdinalIgnoreCase));

        var resultado = consulta.ToList();

        _visibles.Clear();
        foreach (var reserva in resultado)
            _visibles.Add(reserva);

        int total = _servicio.Reservas.Count;
        TituloLista.Text = resultado.Count == total
            ? $"Reservas ({total})"
            : $"Reservas ({resultado.Count} de {total})";

        VacioTitulo.Text = total == 0 ? "No hay reservas" : "Sin resultados";
        VacioDetalle.Text = total == 0
            ? "Toca el botón + para crear una."
            : "Prueba con otra búsqueda o filtro.";
    }

    // Resalta en verde el chip del estado seleccionado
    private void ActualizarChips()
    {
        var chips = new (string Nombre, Border Borde, Label Texto)[]
        {
            ("Todas", ChipTodas, TxtTodas),
            ("Disponible", ChipDisponible, TxtDisponible),
            ("Reservada", ChipReservada, TxtReservada),
            ("Ocupada", ChipOcupada, TxtOcupada)
        };

        foreach (var (nombre, borde, texto) in chips)
        {
            bool activo = nombre == _estadoFiltro;
            borde.BackgroundColor = activo ? Color.FromArgb("#3A6B4F") : Colors.White;
            borde.Stroke = activo ? Color.FromArgb("#3A6B4F") : Color.FromArgb("#E4E2DC");
            texto.TextColor = activo ? Colors.White : Color.FromArgb("#232623");
        }
    }

    // ===================== CREATE =====================

    private async void OnFabTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("CrearReserva");

    // ===================== UPDATE =====================

    // Toque en una tarjeta -> formulario con los datos cargados
    private async void OnTarjetaTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Reserva reserva) return;

        await Shell.Current.GoToAsync("EditarReserva", new Dictionary<string, object>
        {
            ["Reserva"] = reserva
        });
    }

    // ===================== DELETE =====================

    private void OnEliminarClicked(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Reserva reserva) return;

        _pendiente = reserva;
        MensajeEliminar.Text =
            $"¿Desea eliminar la reserva de «{reserva.Cancha}» de {reserva.Solicitante}? " +
            "Podrás deshacerlo unos segundos después.";
        Overlay.IsVisible = true;
    }

    private void OnCancelarEliminar(object? sender, EventArgs e)
    {
        _pendiente = null;
        Overlay.IsVisible = false;
    }

    private async void OnConfirmarEliminar(object? sender, EventArgs e)
    {
        Overlay.IsVisible = false;
        if (_pendiente is null) return;

        _indiceEliminada = _servicio.Eliminar(_pendiente);
        _eliminada = _pendiente;
        _pendiente = null;

        Snackbar.IsVisible = true;
        int miVersion = ++_version;
        await Task.Delay(4000);

        if (miVersion == _version)
        {
            Snackbar.IsVisible = false;
            _eliminada = null;
        }
    }

    private void OnDeshacer(object? sender, TappedEventArgs e)
    {
        if (_eliminada is not null)
        {
            _servicio.Restaurar(_indiceEliminada, _eliminada);
            _eliminada = null;
        }
        _version++;
        Snackbar.IsVisible = false;
    }
}
