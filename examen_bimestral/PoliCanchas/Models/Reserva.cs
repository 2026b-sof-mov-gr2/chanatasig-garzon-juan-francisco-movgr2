namespace PoliCanchas.Models;

/// <summary>Estado de una cancha: se muestra como chip verde / ocre / terracota.</summary>
public enum EstadoCancha
{
    Disponible,
    Reservada,
    Ocupada
}

/// <summary>Entidad del CRUD: una reserva de cancha de la EPN.</summary>
public class Reserva
{
    public int Id { get; set; }
    public string Cancha { get; set; } = "";
    public string Solicitante { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Today;
    public TimeSpan Hora { get; set; } = new TimeSpan(8, 0, 0);
    public EstadoCancha Estado { get; set; } = EstadoCancha.Disponible;

    // ---------- Propiedades de presentación (las usa el XAML con {Binding}) ----------

    public string Detalle => $"{Solicitante} · {Fecha:dd/MM/yyyy} · {Hora:hh\\:mm}";

    public string EstadoTexto => Estado.ToString();

    public string Icono => Cancha switch
    {
        "Cancha de Vóley" => "ic_voley_g",
        "Cancha de Básquet" => "ic_basquet_g",
        _ => "ic_futbol_g"
    };

    public Color FondoChip => Estado switch
    {
        EstadoCancha.Reservada => Color.FromArgb("#F6EEDA"),
        EstadoCancha.Ocupada => Color.FromArgb("#F5E8E2"),
        _ => Color.FromArgb("#E6EFE9")
    };

    public Color TextoChip => Estado switch
    {
        EstadoCancha.Reservada => Color.FromArgb("#7A5712"),
        EstadoCancha.Ocupada => Color.FromArgb("#9C4425"),
        _ => Color.FromArgb("#2B5A40")
    };

    public Color PuntoChip => Estado switch
    {
        EstadoCancha.Reservada => Color.FromArgb("#B8872B"),
        EstadoCancha.Ocupada => Color.FromArgb("#B4532F"),
        _ => Color.FromArgb("#3A6B4F")
    };

    /// <summary>Copia independiente: se edita la copia y solo se guarda al pulsar "Guardar".</summary>
    public Reserva Clonar() => (Reserva)MemberwiseClone();
}
