using System.Collections.ObjectModel;
using PoliCanchas.Models;

namespace PoliCanchas.Services;

/// <summary>
/// Almacén de reservas EN MEMORIA (sin base de datos): los datos viven mientras la app esté abierta.
/// Es un singleton, así todas las pantallas comparten la misma lista.
/// </summary>
public class ReservaService
{
    public static ReservaService Instancia { get; } = new();

    public static readonly string[] Canchas =
    {
        "Cancha de Fútbol",
        "Cancha de Vóley",
        "Cancha de Básquet"
    };

    public static readonly string[] Estados = Enum.GetNames<EstadoCancha>();

    // ObservableCollection avisa a la CollectionView cuando se agrega, quita o reemplaza un elemento
    public ObservableCollection<Reserva> Reservas { get; } = new();

    private int _siguienteId = 1;

    private ReservaService()
    {
        // Datos de ejemplo (los mismos tres estados de los mockups)
        Crear(new Reserva { Cancha = "Cancha de Fútbol", Solicitante = "Club de Fútbol EPN", Hora = new TimeSpan(8, 0, 0), Estado = EstadoCancha.Disponible });
        Crear(new Reserva { Cancha = "Cancha de Vóley", Solicitante = "Estudiante EPN", Hora = new TimeSpan(14, 0, 0), Estado = EstadoCancha.Reservada });
        Crear(new Reserva { Cancha = "Cancha de Básquet", Solicitante = "Selección EPN", Hora = new TimeSpan(16, 0, 0), Estado = EstadoCancha.Ocupada });
    }

    // ===================== CRUD =====================

    /// <summary>CREATE: asigna un Id nuevo y agrega la reserva.</summary>
    public void Crear(Reserva reserva)
    {
        reserva.Id = _siguienteId++;
        Reservas.Add(reserva);
    }

    /// <summary>READ: devuelve una reserva por Id (la lista completa es la propiedad Reservas).</summary>
    public Reserva? Obtener(int id) => Reservas.FirstOrDefault(r => r.Id == id);

    /// <summary>UPDATE: reemplaza la reserva con el mismo Id. Devuelve false si no existe.</summary>
    public bool Actualizar(Reserva reserva)
    {
        int indice = IndiceDe(reserva.Id);
        if (indice < 0) return false;
        Reservas[indice] = reserva;   // Replace -> la lista se refresca sola
        return true;
    }

    /// <summary>DELETE: quita la reserva y devuelve la posición que ocupaba (-1 si no estaba).</summary>
    public int Eliminar(Reserva reserva)
    {
        int indice = IndiceDe(reserva.Id);
        if (indice >= 0) Reservas.RemoveAt(indice);
        return indice;
    }

    /// <summary>Vuelve a insertar una reserva eliminada en su posición original (Deshacer).</summary>
    public void Restaurar(int indice, Reserva reserva)
    {
        int destino = Math.Clamp(indice, 0, Reservas.Count);
        Reservas.Insert(destino, reserva);
    }

    // ===================== Validación =====================

    /// <summary>True si ya existe otra reserva de la misma cancha, fecha y hora.</summary>
    public bool ExisteConflicto(string cancha, DateTime fecha, TimeSpan hora, int? ignorarId = null)
        => Reservas.Any(r => r.Id != ignorarId
                             && r.Cancha == cancha
                             && r.Fecha.Date == fecha.Date
                             && r.Hora == hora);

    private int IndiceDe(int id)
    {
        for (int i = 0; i < Reservas.Count; i++)
            if (Reservas[i].Id == id) return i;
        return -1;
    }
}
